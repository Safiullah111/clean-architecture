using VRLBioVeriSys.Application.Contract.Common;

namespace VRLBioVeriSys.Application.Contract.Services.Roles;

public interface IRoleAppService
{
    Task<ApiResponse<RoleDto>> GetAsync(Guid id);

    Task<ApiResponse<List<RoleDto>>> GetListAsync(GetRoleListDto input);

    Task<ApiResponse<Guid>> CreateAsync(CreateRoleDto input);

    Task<ApiResponse<bool>> UpdateAsync(Guid id, UpdateRoleDto input);

    Task<ApiResponse<bool>> DeleteAsync(Guid id);
}
