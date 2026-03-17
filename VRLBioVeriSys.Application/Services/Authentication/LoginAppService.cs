using Microsoft.EntityFrameworkCore;
using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Contract.Common.Expections;
using VRLBioVeriSys.Domain.Configurations.GenericRepository;
using VRLBioVeriSys.Domain.Services.Users;
using VRLBioVeriSys.Domain.Shared;
using Microsoft.Extensions.Logging;
using VRLBioVeriSys.Application.Common.Mapping;
using VRLBioVeriSys.Application.Services.Contract.Authentication;
using VRLBioVeriSys.Application.Services.Contract.JwtServices;
using VRLBioVeriSys.Domain.Services.JwtServices;
using VRLBioVeriSys.EntityFrameWork.Configurations.UnitOfWork;
using VRLBioVeriSys.Application.Services.Contract.BiometricDevices;
using VRLBIOVERISYS.Domain.Services.BiometricDevices;
using VRLBioVeriSys.Application.Contract.Common.Expections.BusinessExceptions;

namespace VRLBioVeriSys.Application.Services.Authentication;

public class LoginAppService : ILoginAppService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IRepositoryBase<UserLogin, Guid> _userLoginRepository;
    private readonly IRepositoryBase<LoginFailure, Guid> _userLoginFailureRepsitory;
    private readonly IRepositoryBase<UserLoginHistory, Guid> _userLoginHistoryRepository;
    private readonly IRepositoryBase<BiometricDevice, Guid> _biometricDeviceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LoginAppService(
        IUserRepository userRepository,
        IRepositoryBase<UserLogin, Guid> userLoginRepsitory,
        IRepositoryBase<LoginFailure, Guid> userLoginFailureRepsitory,
        IRepositoryBase<UserLoginHistory, Guid> userLoginHistoryRepository,
        IRepositoryBase<BiometricDevice, Guid> biometricDeviceRepository,
        ITokenService tokenService,
        IUnitOfWork unitOfWork
    )
    {
        _userRepository = userRepository;
        _userLoginRepository = userLoginRepsitory;
        _userLoginFailureRepsitory = userLoginFailureRepsitory;
        _userLoginHistoryRepository = userLoginHistoryRepository;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
        _biometricDeviceRepository = biometricDeviceRepository;
    }

    public async Task<ApiResponse<JwtTokenDto>> LoginAsync(LoginRequestDto login)
    {
        var source = login.Source ?? LoginSource.Api;
        var user = await _userRepository.GetUserAsync(login.Email);



        if (user == null)
        {
            await TryRecordLoginHistoryAsync(null, false, source, login.IpAddress, login.UserAgent, login.DeviceId, "User not found");
            LoggerAccessor.Logger.LogInformation("User login attempt. Email: {Email}", login.Email);
            throw new UserNotFoundException(login.Email, VRLBioVeriSysDomainCode.UserNotFound);
        }
        if (source == LoginSource.BiometricDevice)
        {
            if (!_biometricDeviceRepository.GetAll().Any(d => d.Id == login.DeviceId))
            {
                // message: email, code: user-not-found key
                throw new UserNotFoundException(login.Email, VRLBioVeriSysDomainCode.UserNotFound);
            }
        }

        if (!(await _userRepository.CheckPasswordAsync(login.Email, login.Password, true)))
        {
            LoggerAccessor.Logger.LogInformation("User login attempt with invalid password. Email: {Email}",
                login.Email);
            user.AccessFailedCount++;

            if (user.AccessFailedCount >= 5)
            {
                user.LockoutEnd = DateTime.UtcNow.AddMinutes(15);
                await TryRecordLoginHistoryAsync(user.Id, false, source, login.IpAddress, login.UserAgent, login.DeviceId, "Account locked due to 5 failed attempts");
            }
            else
            {
                await TryRecordLoginHistoryAsync(user.Id, false, source, login.IpAddress, login.UserAgent, login.DeviceId, "Invalid Credentials");
            }
            return ApiResponse<JwtTokenDto>.Fail(new ApiError
            {
                Code = VRLBioVeriSysDomainCode.InvalidCredential,
                Message = "Invalid Credentials"
            });
        }

        if (!user.IsActive)
        {
            await TryRecordLoginHistoryAsync(user.Id, false, source, login.IpAddress, login.UserAgent, login.DeviceId, "User inactive");
            LoggerAccessor.Logger.LogCritical("Inactive user login attempt. Email: {Email}", login.Email);
            throw new UserInactiveException(login.Email, VRLBioVeriSysDomainCode.UserInactive);
        }

        if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.UtcNow)
        {
            await TryRecordLoginHistoryAsync(user.Id, false, source, login.IpAddress, login.UserAgent, login.DeviceId, "Account locked");
            LoggerAccessor.Logger.LogWarning("Locked out user login attempt. Email: {Email}", login.Email);
            throw new AccountLockedException(login.Email, VRLBioVeriSysDomainCode.AccountLocked);
        }

        user.AccessFailedCount = 0;
        user.LockoutEnd = null;
        await TryRecordLoginHistoryAsync(user.Id, true, source, login.IpAddress, login.UserAgent, login.DeviceId, null);
        LoggerAccessor.Logger.LogInformation("Successful login. Email: {Email}", login.Email);

        var jwtTokenDto = ObjectMapper.Mapper.Map<JwtTokenDto>(_tokenService.GenerateJwtToken(user));


        await _tokenService.SetRefreshTokenAsync(user, jwtTokenDto.RefreshToken, DateTime.UtcNow.AddDays(7));

        return ApiResponse<JwtTokenDto>.Ok(jwtTokenDto);
    }

    private async Task TryRecordLoginHistoryAsync(Guid? userId, bool isSuccess, LoginSource source, string? ipAddress, string? userAgent, Guid? deviceId, string? failureReason)
    {
        try
        {
            await _userLoginHistoryRepository.AddAsync(new UserLoginHistory
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                LoginTime = DateTime.UtcNow,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                DeviceId = deviceId.ToString(),
                Source = source,
                IsSuccess = isSuccess,
                FailureReason = failureReason
            });

            await _unitOfWork.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            LoggerAccessor.Logger.LogWarning(ex, "Failed to record login history. Authentication flow continues.");
        }
    }


    public async Task<ApiResponse<JwtTokenDto>> RefreshTokenAsync(RefreshTokenRequestDto requestDto)
    {
        var user = await _userRepository.GetUserAsync(requestDto.UserEmail);

        if (user == null)
            throw new UserNotFoundException(requestDto.UserEmail, VRLBioVeriSysDomainCode.UserNotFound);

        var savedToken = await _tokenService.GetRefreshTokenAsync(user);

        if (!_tokenService.ValidateRefreshToken(requestDto.Token, savedToken, DateTime.UtcNow.AddDays(7)))
            throw new RefershTokenException(requestDto.UserEmail, VRLBioVeriSysDomainCode.InvalidCredential);
        var newJwtTokenDto = ObjectMapper.Mapper.Map<JwtTokenDto>(_tokenService.GenerateJwtToken(user));


        var newRefreshToken = _tokenService.GenerateRefreshToken();

        await _tokenService.SetRefreshTokenAsync(user, newRefreshToken, DateTime.UtcNow.AddDays(7));

        return ApiResponse<JwtTokenDto>.Ok(newJwtTokenDto);
    }

    public async Task<ApiResponse<JwtTokenDto>> LogoutAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
            throw new UserNotFoundException(userId.ToString(), VRLBioVeriSysDomainCode.UserNotFound);

        await _tokenService.RemoveRefreshTokenAsync(user);

        return ApiResponse<JwtTokenDto>.Ok(null);
    }
}