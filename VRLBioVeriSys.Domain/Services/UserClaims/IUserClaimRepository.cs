using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace VRLBIOVERISYS.Domain.Services.UserClaims;

public interface IUserClaimRepository
{
    Task<List<UserClaim>> GetClaimsAsync(Guid userId);

    Task<bool> AddClaimAsync(Guid userId, UserClaim claim);

    Task<bool> RemoveClaimAsync(Guid userId, UserClaim claim);

    Task<bool> ReplaceClaimsAsync(Guid userId, List<UserClaim> claims);
}

