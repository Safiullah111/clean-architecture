using Microsoft.AspNetCore.Identity;
using VRLBioVeriSys.EntityFrameWork.Identity;
using VRLBioVeriSys.EntityFrameWork.Exceptions;
using VRLBIOVERISYS.Domain.Services.UserRoles;

namespace VRLBIOVERISYS.EntityFrameWork.Repositories.UserRoles;

public class EfCoreUserRoleRepository : IUserRoleRepository
{
    private readonly UserManager<ApplicationUser> _userManager;

    public EfCoreUserRoleRepository(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<UserRole?> GetUserRolesAsync(Guid userId)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user == null)
                return null;

            var roles = await _userManager.GetRolesAsync(user);

            return new UserRole
            {
                UserId = userId,
                Roles = roles.ToList()
            };
        }
        catch (Exception ex)
        {
            throw new GetByIdAsyncException<string>(
                "Failed to retrieve user roles",
                ex
            );
        }
    }

    public async Task<bool> AssignRoleAsync(Guid userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
            return false;

        var result = await _userManager.AddToRoleAsync(user, role);

        if (!result.Succeeded)
        {
            throw new UpdateAsyncException<IdentityError>(
                "Failed to assign role to user",
                null,
                result.Errors.ToList()
            );
        }

        return true;
    }

    public async Task<bool> RemoveRoleAsync(Guid userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
            return false;

        var result = await _userManager.RemoveFromRoleAsync(user, role);

        if (!result.Succeeded)
        {
            throw new DeleteAsyncException<IdentityError>(
                "Failed to remove role from user",
                null,
                result.Errors.ToList()
            );
        }

        return true;
    }

    public async Task<bool> AssignRolesAsync(Guid userId, List<string> roles)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
            return false;

        var currentRoles = await _userManager.GetRolesAsync(user);

        var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);

        if (!removeResult.Succeeded)
        {
            throw new UpdateAsyncException<IdentityError>(
                "Failed to remove existing roles from user",
                null,
                removeResult.Errors.ToList()
            );
        }

        var addResult = await _userManager.AddToRolesAsync(user, roles);

        if (!addResult.Succeeded)
        {
            throw new AddAsyncException<IdentityError>(
                "Failed to assign roles to user",
                null,
                addResult.Errors.ToList()
            );
        }

        return true;
    }
}