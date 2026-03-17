using VRLBioVeriSys.Domain.Configurations.GenericRepository;

namespace VRLBioVeriSys.Domain.Services.Roles;

public interface IRoleRepository
{
    Task<Guid> AddRoleAsync(Role role);

    Task<bool> UpdateRoleAsync(Guid id, Role role);

    Task<bool> DeleteRoleAsync(Guid id);

    Task<List<Role>> GetListAsync(
        int skipCount,
        int maxResultCount,
        string? sorting,
        string? filter = null
    );

    Task<long> GetCountAsync(string? filter = null);

    Task<Role?> GetRoleAsync(Guid id);
}