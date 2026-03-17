using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using VRLBioVeriSys.EntityFrameWork.Exceptions;
using VRLBioVeriSys.EntityFrameWork.Identity;
using VRLBIOVERISYS.Domain.Services.UserClaims;

namespace VRLBIOVERISYS.EntityFrameWork.Repositories.UserClaims;

public class EfCoreUserClaimRepository : IUserClaimRepository
{
    private readonly UserManager<ApplicationUser> _userManager;

    public EfCoreUserClaimRepository(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<List<UserClaim>> GetClaimsAsync(Guid userId)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user == null)
            {
                return new List<UserClaim>();
            }

            var identityClaims = await _userManager.GetClaimsAsync(user);

            return identityClaims
                .Select(c => new UserClaim
                {
                    UserId = userId,
                    ClaimType = c.Type,
                    ClaimValue = c.Value
                })
                .ToList();
        }
        catch (Exception ex)
        {
            throw new GetByIdAsyncException<string>(
                "Failed to retrieve user claims",
                ex
            );
        }
    }

    public async Task<bool> AddClaimAsync(Guid userId, UserClaim claim)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
        {
            return false;
        }

        var identityClaim = new Claim(claim.ClaimType, claim.ClaimValue);
        var result = await _userManager.AddClaimAsync(user, identityClaim);

        if (!result.Succeeded)
        {
            throw new AddAsyncException<IdentityError>(
                "Failed to add claim to user",
                null,
                result.Errors.ToList()
            );
        }

        return true;
    }

    public async Task<bool> RemoveClaimAsync(Guid userId, UserClaim claim)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
        {
            return false;
        }

        var identityClaim = new Claim(claim.ClaimType, claim.ClaimValue);
        var result = await _userManager.RemoveClaimAsync(user, identityClaim);

        if (!result.Succeeded)
        {
            throw new DeleteAsyncException<IdentityError>(
                "Failed to remove claim from user",
                null,
                result.Errors.ToList()
            );
        }

        return true;
    }

    public async Task<bool> ReplaceClaimsAsync(Guid userId, List<UserClaim> claims)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
        {
            return false;
        }

        var currentClaims = await _userManager.GetClaimsAsync(user);

        var removeResult = await _userManager.RemoveClaimsAsync(user, currentClaims);

        if (!removeResult.Succeeded)
        {
            throw new UpdateAsyncException<IdentityError>(
                "Failed to remove existing claims from user",
                null,
                removeResult.Errors.ToList()
            );
        }

        var newClaims = claims.Select(c => new Claim(c.ClaimType, c.ClaimValue)).ToList();

        var addResult = await _userManager.AddClaimsAsync(user, newClaims);

        if (!addResult.Succeeded)
        {
            throw new AddAsyncException<IdentityError>(
                "Failed to assign claims to user",
                null,
                addResult.Errors.ToList()
            );
        }

        return true;
    }
}

