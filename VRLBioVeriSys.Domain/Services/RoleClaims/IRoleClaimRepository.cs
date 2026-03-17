using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace VRLBIOVERISYS.Domain.Services.RoleClaims;

public interface IRoleClaimRepository
{
    Task<List<RoleClaim>> GetClaimsAsync(Guid roleId);

    Task<bool> AddClaimAsync(Guid roleId, RoleClaim claim);

    Task<bool> RemoveClaimAsync(Guid roleId, RoleClaim claim);

    Task<bool> ReplaceClaimsAsync(Guid roleId, List<RoleClaim> claims);
}

