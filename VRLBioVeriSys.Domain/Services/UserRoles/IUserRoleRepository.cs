namespace VRLBIOVERISYS.Domain.Services.UserRoles;

public interface IUserRoleRepository
{
    Task<UserRole?> GetUserRolesAsync(Guid userId);

    Task<bool> AssignRoleAsync(Guid userId, string role);

    Task<bool> RemoveRoleAsync(Guid userId, string role);

    Task<bool> AssignRolesAsync(Guid userId, List<string> roles);
}
