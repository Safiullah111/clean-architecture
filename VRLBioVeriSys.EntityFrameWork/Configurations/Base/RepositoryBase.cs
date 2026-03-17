using Microsoft.EntityFrameworkCore;
using VRLBioVeriSys.Domain.Configurations.GenericRepository;
using VRLBioVeriSys.Domain.Shared.Common.BaseEntity;

namespace VRLBioVeriSys.EntityFrameWork.Configurations.Base;


public class RepositoryBase<TEntity, TKey, TContext> : IRepositoryBase<TEntity, TKey>
    where TEntity : BaseEntity<TKey>
    where TContext : DbContext
{
    private readonly TContext _context;
    private readonly DbSet<TEntity> _dbSet;

    public RepositoryBase(TContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public async Task<TEntity?> GetByIdAsync(TKey id)
        => await _dbSet.FindAsync(id);

    public async Task<List<TEntity>> GetListAsync()
        => await _dbSet.AsNoTracking().Where(x => !x.IsDeleted).ToListAsync();

    public IQueryable<TEntity> GetAll()
        => _dbSet.AsQueryable().Where(x => !x.IsDeleted);

    public async Task AddAsync(TEntity entity)
        => await _dbSet.AddAsync(entity);

    public void UpdateAsync(TEntity entity)
    {
        entity.DateUpdated = DateTimeOffset.Now;
        _dbSet.Update(entity);
    }

    public void DeleteAsync(TEntity entity)
    {
        // Soft delete
        entity.IsDeleted = true;
        entity.DateDeleted = DateTimeOffset.Now;
        _dbSet.Update(entity);
    }
}