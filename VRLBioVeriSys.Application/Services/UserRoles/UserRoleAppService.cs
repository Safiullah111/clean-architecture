using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Contract.Common.Expections;
using VRLBioVeriSys.Application.Services.Contract.UserRoles;
using VRLBioVeriSys.Domain.Shared;
using VRLBIOVERISYS.Domain.Services.UserRoles;

namespace VRLBioVeriSys.Application.Services.UserRoles;

public class UserRoleAppService : IUserRoleAppService
{
    private readonly IUserRoleRepository _userRoleRepository;

    public UserRoleAppService(IUserRoleRepository userRoleRepository)
    {
        _userRoleRepository = userRoleRepository;
    }

    public async Task<ApiResponse<UserRoleDto>> GetUserRolesAsync(Guid userId)
    {
        var userRoles = await _userRoleRepository.GetUserRolesAsync(userId);

        if (userRoles == null)
        {
            throw new UserException(userId.ToString(), VRLBioVeriSysDomainCode.UserNotFound);
        }

        var dto = new UserRoleDto
        {
            UserId = userRoles.UserId,
            Roles = userRoles.Roles
        };

        return ApiResponse<UserRoleDto>.Ok(dto, VRLBioVeriSysDomainCode.UserRetrievedSuccessfully);
    }

    public async Task<ApiResponse<bool>> AssignRoleAsync(Guid userId, string role)
    {
        var result = await _userRoleRepository.AssignRoleAsync(userId, role);

        if (!result)
        {
            throw new UserException(userId.ToString(), VRLBioVeriSysDomainCode.UserUpdateFailed);
        }

        return ApiResponse<bool>.Ok(true, VRLBioVeriSysDomainCode.UserSuccessfullyUpdated);
    }

    public async Task<ApiResponse<bool>> RemoveRoleAsync(Guid userId, string role)
    {
        var result = await _userRoleRepository.RemoveRoleAsync(userId, role);

        if (!result)
        {
            throw new UserException(userId.ToString(), VRLBioVeriSysDomainCode.UserUpdateFailed);
        }

        return ApiResponse<bool>.Ok(true, VRLBioVeriSysDomainCode.UserSuccessfullyUpdated);
    }

    public async Task<ApiResponse<bool>> AssignRolesAsync(Guid userId, List<string> roles)
    {
        var result = await _userRoleRepository.AssignRolesAsync(userId, roles);

        if (!result)
        {
            throw new UserException(userId.ToString(), VRLBioVeriSysDomainCode.UserUpdateFailed);
        }

        return ApiResponse<bool>.Ok(true, VRLBioVeriSysDomainCode.UserSuccessfullyUpdated);
    }
}
