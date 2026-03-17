using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VRLBioVeriSys.Domain.Services.Roles;
using VRLBioVeriSys.EntityFrameWork.Identity;

namespace VRLBioVeriSys.EntityFrameWork.Repositories.Roles;

public class EfCoreRoleRepository : IRoleRepository
{
    private readonly RoleManager<ApplicationRole> _roleManager;

    public EfCoreRoleRepository(RoleManager<ApplicationRole> roleManager)
    {
        _roleManager = roleManager;
    }

    public async Task<Guid> AddRoleAsync(Role role)
    {
        var entity = MapToApplicationRole(role);
        var result = await _roleManager.CreateAsync(entity);
        return result.Succeeded ? entity.Id : Guid.Empty;
    }

    public async Task<bool> UpdateRoleAsync(Guid id, Role role)
    {
        var entity = await _roleManager.Roles.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        entity.Description = role.Description ?? entity.Description;
        entity.Name = role.Name ?? entity.Name;
        entity.NormalizedName = role.Name.ToUpperInvariant() ??entity.Description ;

        var result = await _roleManager.UpdateAsync(entity);
        return result.Succeeded;
    }

    public async Task<bool> DeleteRoleAsync(Guid id)
    {
        var entity = await _roleManager.Roles.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        var result = await _roleManager.DeleteAsync(entity);
        return result.Succeeded;
    }

    public async Task<long> GetCountAsync(string? filter = null)
    {
        return await Queryable(filter).LongCountAsync();
    }

    public async Task<List<Role>> GetListAsync(int skipCount, int maxResultCount, string? sorting,
        string? filter = null)
    {
        var query = Queryable(filter)
            .Skip(skipCount)
            .Take(maxResultCount);

        var list = await query.ToListAsync(); 

        return list.Select(MapToRole).ToList(); 
    }

    public async Task<Role?> GetRoleAsync(Guid id)
    {
        var entity = await _roleManager.Roles.FirstOrDefaultAsync(x => x.Id == id);
        return MapToRole(entity);
    }

    private IQueryable<ApplicationRole> Queryable(string? filter = null)
    {
        var query = _roleManager.Roles.AsQueryable();
        if (!string.IsNullOrWhiteSpace(filter))
            query = query.Where(r => r.Name.Contains(filter!));
        return query;
    }

    private ApplicationRole MapToApplicationRole(Role role)
    {
        return new ApplicationRole()
        {
            Id = role.Id == Guid.Empty ? Guid.NewGuid() : role.Id,
            Name = role.Name,
            Description = role.Description,
            NormalizedName = role.Name.ToUpperInvariant(),
        };
    }

    private Role MapToRole(ApplicationRole? role)
    {
        if (role == null) return null!;
        return new Role()
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            NormalizedName = role.NormalizedName,
        };
    }
}