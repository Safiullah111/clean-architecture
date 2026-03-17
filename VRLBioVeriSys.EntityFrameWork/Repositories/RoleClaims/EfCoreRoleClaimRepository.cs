using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using VRLBioVeriSys.EntityFrameWork.Exceptions;
using VRLBioVeriSys.EntityFrameWork.Identity;
using VRLBIOVERISYS.Domain.Services.RoleClaims;

namespace VRLBIOVERISYS.EntityFrameWork.Repositories.RoleClaims;

public class EfCoreRoleClaimRepository : IRoleClaimRepository
{
    private readonly RoleManager<ApplicationRole> _roleManager;

    public EfCoreRoleClaimRepository(RoleManager<ApplicationRole> roleManager)
    {
        _roleManager = roleManager;
    }

    public async Task<List<RoleClaim>> GetClaimsAsync(Guid roleId)
    {
        try
        {
            var role = await _roleManager.FindByIdAsync(roleId.ToString());

            if (role == null)
            {
                return new List<RoleClaim>();
            }

            var identityClaims = await _roleManager.GetClaimsAsync(role);

            return identityClaims
                .Select(c => new RoleClaim
                {
                    RoleId = roleId,
                    ClaimType = c.Type,
                    ClaimValue = c.Value
                })
                .ToList();
        }
        catch (Exception ex)
        {
            throw new GetByIdAsyncException<string>(
                "Failed to retrieve role claims",
                ex
            );
        }
    }

    public async Task<bool> AddClaimAsync(Guid roleId, RoleClaim claim)
    {
        var role = await _roleManager.FindByIdAsync(roleId.ToString());

        if (role == null)
        {
            return false;
        }

        var identityClaim = new Claim(claim.ClaimType, claim.ClaimValue);
        var result = await _roleManager.AddClaimAsync(role, identityClaim);

        if (!result.Succeeded)
        {
            throw new AddAsyncException<IdentityError>(
                "Failed to add claim to role",
                null,
                result.Errors.ToList()
            );
        }

        return true;
    }

    public async Task<bool> RemoveClaimAsync(Guid roleId, RoleClaim claim)
    {
        var role = await _roleManager.FindByIdAsync(roleId.ToString());

        if (role == null)
        {
            return false;
        }

        var identityClaim = new Claim(claim.ClaimType, claim.ClaimValue);
        var result = await _roleManager.RemoveClaimAsync(role, identityClaim);

        if (!result.Succeeded)
        {
            throw new DeleteAsyncException<IdentityError>(
                "Failed to remove claim from role",
                null,
                result.Errors.ToList()
            );
        }

        return true;
    }

    public async Task<bool> ReplaceClaimsAsync(Guid roleId, List<RoleClaim> claims)
    {
        var role = await _roleManager.FindByIdAsync(roleId.ToString());

        if (role == null)
        {
            return false;
        }

        var currentClaims = await _roleManager.GetClaimsAsync(role);
        foreach (var claim in currentClaims)
        {
            var removeResult = await _roleManager.RemoveClaimAsync(role, claim);
            if (!removeResult.Succeeded)
            {
                throw new UpdateAsyncException<IdentityError>(
                    "Failed to remove existing claims from role",
                    null,
                    removeResult.Errors.ToList()
                );
            }
        }



        var newClaims = claims.Select(c => new Claim(c.ClaimType, c.ClaimValue)).ToList();

        foreach (var claim in newClaims)
        {
            var addResult = await _roleManager.AddClaimAsync(role, claim);
            if (!addResult.Succeeded)
            {
                throw new AddAsyncException<IdentityError>(
                    "Failed to assign claims to role",
                    null,
                    addResult.Errors.ToList()
                );
            }
        }

        return true;
    }
}

