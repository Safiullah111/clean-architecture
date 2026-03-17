using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VRLBioVeriSys.Domain.Services.Users;
using VRLBioVeriSys.EntityFrameWork.Exceptions;
using VRLBioVeriSys.EntityFrameWork.Identity;

namespace VRLBioVeriSys.EntityFrameWork.Repositories.Users;

public class EfCoreUserRepository : IUserRepository
{
    private readonly UserManager<ApplicationUser> _userManager;

    public EfCoreUserRepository(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;

    }


    public async Task<bool> CheckPasswordAsync(string email, string password, bool lockoutOnFailure)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return false;

        return await _userManager.CheckPasswordAsync(user, password);
    }


    public async Task<bool> ValidateUserPasswordAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return false;
        return await _userManager.CheckPasswordAsync(user, password);
    }

    public async Task AssignRoleAsync(Guid userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user != null)
            await _userManager.AddToRoleAsync(user, role);
    }


  

    public async Task<User?> GetByIdAsync(Guid id)
    {
        var user = await _userManager.Users
            .Where(x => x.Id == id)
            .Select(x => new User
            {
                Id = x.Id,
                UserName = x.UserName,
                UserEmail = x.Email,
                FirstName = x.FirstName,
                LastName = x.LastName,
                IsActive = true
            })
            .FirstOrDefaultAsync();

        return user;
    }

    public async Task<List<User>> GetListAsync(
        int skipCount,
        int maxResultCount,
        string? sorting,
        string? filter = null)
    {
        IQueryable<ApplicationUser> query = _userManager.Users;

        // -------------------- FILTERING --------------------
        if (!string.IsNullOrWhiteSpace(filter))
        {
            filter = filter.ToLower();

            query = query.Where(x =>
                x.UserName.ToLower().Contains(filter) ||
                x.Email.ToLower().Contains(filter) ||
                x.FirstName.ToLower().Contains(filter) ||
                x.LastName.ToLower().Contains(filter));
        }

        // -------------------- SORTING --------------------
        query = sorting?.ToLower() switch
        {
            "username" => query.OrderBy(x => x.UserName),
            "username_desc" => query.OrderByDescending(x => x.UserName),

            "email" => query.OrderBy(x => x.Email),
            "email_desc" => query.OrderByDescending(x => x.Email),

            "firstname" => query.OrderBy(x => x.FirstName),
            "firstname_desc" => query.OrderByDescending(x => x.FirstName),

            "lastname" => query.OrderBy(x => x.LastName),
            "lastname_desc" => query.OrderByDescending(x => x.LastName),

            _ => query.OrderBy(x => x.UserName) // default sorting
        };

        // -------------------- PAGINATION --------------------
        query = query
            .Skip((int)skipCount)
            .Take((int)maxResultCount);

        // -------------------- MAPPING --------------------
        var users = await query
            .Select(x => new User
            {
                Id = x.Id,
                UserName = x.UserName,
                UserEmail = x.Email,
                FirstName = x.FirstName,
                LastName = x.LastName,
                IsActive = true
            })
            .ToListAsync();

        return users;
    }

    public async Task<User?> GetUserAsync(string email)
    {
        var user = (await _userManager.FindByEmailAsync(email));
        return new MapUserEntity().MapToUser(user);
    }

    public async Task AddUserLoginAsync(UserLogin user)
    {
        var applicationUser = await _userManager.FindByIdAsync(user.UserId.ToString());

        if (applicationUser == null)
            return;

        var loginInfo = new UserLoginInfo(
            user.LoginProvider,
            user.ProviderKey,
            user.ProviderDisplayName
        );

        var result = await _userManager.AddLoginAsync(applicationUser, loginInfo);

        if (!result.Succeeded)
        {
            throw new AddAsyncException<IdentityError>(
                "Failed to add user login",
                null,
                result.Errors.ToList()
            );
        }

    }

    public async Task<List<User>> GetListAsync()
    {
        return await _userManager.Users
            .Select(x => new User
            {
                Id = x.Id,
                UserName = x.UserName,
                UserEmail = x.Email,
                FirstName = x.FirstName,
                LastName = x.LastName,
                IsActive = true
            })
            .ToListAsync();
    }


    public Task<IQueryable<User>> GetAll()
    {
        var query = _userManager.Users
            .Select(x => new User
            {
                Id = x.Id,
                UserName = x.UserName,
                UserEmail = x.Email,
                FirstName = x.FirstName,
                LastName = x.LastName,
                IsActive = true
            });

        return Task.FromResult(query);
    }


    public async Task<Guid> AddAsync(User entity)
    {
        try
        {
            var user = new MapUserEntity().MapToApplicationUser(entity);

            var result = await _userManager.CreateAsync(user, entity.Password);

            if (!result.Succeeded)
            {
                throw new AddAsyncException<IdentityError>(
                    "User creation failed",
                    null,
                    result.Errors.ToList()
                );
            }

            return user.Id;
        }
        catch (AddAsyncException<IdentityError>)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AddAsyncException<string>(
                "Unexpected error occurred while creating user",
                ex
            );
        }
    }


    public async Task<bool> UpdateAsync(User entity, Guid id)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(id.ToString());

            if (user == null)
                return false;

            user.UserName = entity.UserName ?? user.UserName;
            user.Email = entity.UserEmail ?? user.Email;
            user.FirstName = entity.FirstName ?? user.FirstName;
            user.LastName = entity.LastName ?? user.LastName;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                throw new UpdateAsyncException<IdentityError>(
                    "User update failed",
                    null,
                    result.Errors.ToList()
                );
            }

            return true;
        }
        catch (UpdateAsyncException<IdentityError>)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new UpdateAsyncException<string>(
                "Unexpected error occurred while updating user",
                ex
            );
        }
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(id.ToString());

            if (user == null)
                return false;

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                throw new DeleteAsyncException<IdentityError>(
                    "User deletion failed",
                    null,
                    result.Errors.ToList()
                );
            }

            return true;
        }
        catch (DeleteAsyncException<IdentityError>)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new DeleteAsyncException<string>(
                "Unexpected error occurred while deleting user",
                ex
            );
        }
    }
}