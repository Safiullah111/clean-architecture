using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VRLBioVeriSys.Application.Contract.Common;

namespace VRLBioVeriSys.Application.Services.Contract.RoleClaims;

public interface IRoleClaimAppService
{
    Task<ApiResponse<List<RoleClaimDto>>> GetClaimsAsync(Guid roleId);

    Task<ApiResponse<bool>> AddClaimAsync(Guid roleId, CreateRoleClaimDto input);

    Task<ApiResponse<bool>> RemoveClaimAsync(Guid roleId, DeleteRoleClaimDto input);

    Task<ApiResponse<bool>> ReplaceClaimsAsync(Guid roleId, List<UpdateRoleClaimDto> input);
}

