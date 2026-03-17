using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Contract.Common.Expections;
using VRLBioVeriSys.Application.Contract.Services.Users;
using VRLBioVeriSys.Domain.Shared;
using VRLBioVeriSys.Application.Common.Mapping;
using VRLBioVeriSys.Application.Configurations.GenericServices;
using VRLBioVeriSys.Domain.Services.Users;
using AutoMapper.Internal.Mappers;
using VRLBioVeriSys.Application.Services.Users.CurrentUsers;

namespace VRLBioVeriSys.Application.Services.Users;

public class UserAppService : IUserAppServices
{
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUser _currentUser;

    public UserAppService(IUserRepository userRepository, ICurrentUser currentUser)
    {
        _userRepository = userRepository;
        _currentUser = currentUser;
    }

    public async Task<ApiResponse<UserDto>> GetAsync(Guid id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        var userDto = ObjectMapper.Mapper.Map<UserDto>(user);

        if (user == null)
        {
            throw new UserNotFoundException(id.ToString(), VRLBioVeriSysDomainCode.UserNotFound);
        }

        return ApiResponse<UserDto>.Ok(userDto, VRLBioVeriSysDomainCode.UserRetrievedSuccessfully);
    }

    public async Task<ApiResponse<List<UserDto>>> GetListAsync(GetUserListDto input)
    {
        var currentUserId = _currentUser.Id;
        var name = _currentUser.UserName;
        var users = await _userRepository.GetListAsync(input.SkipCount, input.MaxResultCount, input.Sorting,
            input.Filter);
        var getUser = ObjectMapper.Mapper.Map<List<UserDto>>(users);

        return ApiResponse<List<UserDto>>.Ok(getUser, VRLBioVeriSysDomainCode.UserRetrievedSuccessfully);
    }

    public async Task<ApiResponse<Guid>> CreateAsync(CreateUserDto input)
    {
        var user = ObjectMapper.Mapper.Map<User>(input);
        var id = await _userRepository.AddAsync(user);
        if (id == Guid.Empty)
        {
            throw new UserException(user.UserEmail ?? user.FirstName, VRLBioVeriSysDomainCode.UserCreationFailed);
        }

        return ApiResponse<Guid>.Ok(id, VRLBioVeriSysDomainCode.UserSuccessfullyCreated);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(Guid id, UpdateUserDto input)
    {
        var updated = await _userRepository.UpdateAsync(ObjectMapper.Mapper.Map<User>(input), id);
        if (!updated)
        {
            throw new UserException(id.ToString(), VRLBioVeriSysDomainCode.UserUpdateFailed);
        }

        return ApiResponse<bool>.Ok(true, VRLBioVeriSysDomainCode.UserSuccessfullyUpdated);
    }

    public new async Task<ApiResponse<bool>> DeleteAsync(Guid id)
    {
        bool deleted = await _userRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new UserException(id.ToString(), VRLBioVeriSysDomainCode.UserDeletionFailed);
        }

        return ApiResponse<bool>.Ok(true, VRLBioVeriSysDomainCode.UserDeletedSuccessfully);
    }
}