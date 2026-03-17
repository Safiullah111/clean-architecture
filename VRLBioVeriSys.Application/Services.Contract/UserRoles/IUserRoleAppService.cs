using VRLBioVeriSys.Application.Contract.Common;

namespace VRLBioVeriSys.Application.Services.Contract.UserRoles;

public interface IUserRoleAppService
{
    Task<ApiResponse<UserRoleDto>> GetUserRolesAsync(Guid userId);

    Task<ApiResponse<bool>> AssignRoleAsync(Guid userId, string role);

    Task<ApiResponse<bool>> RemoveRoleAsync(Guid userId, string role);

    Task<ApiResponse<bool>> AssignRolesAsync(Guid userId, List<string> roles);
}
