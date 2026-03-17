using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VRLBioVeriSys.Application.Contract.Common;

namespace VRLBioVeriSys.Application.Services.Contract.UserClaims;

public interface IUserClaimAppService
{
    Task<ApiResponse<List<UserClaimDto>>> GetClaimsAsync(Guid userId);

    Task<ApiResponse<bool>> AddClaimAsync(Guid userId, CreateUserClaimDto input);

    Task<ApiResponse<bool>> RemoveClaimAsync(Guid userId, DeleteUserClaimDto input);

    Task<ApiResponse<bool>> ReplaceClaimsAsync(Guid userId, List<UpdateUserClaimDto> input);
}

