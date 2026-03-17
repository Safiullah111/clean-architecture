
using VRLBioVeriSys.Domain.Shared.Common.BaseEntity;

namespace VRLBioVeriSys.Domain.Configurations.GenericRepository;

public interface IRepositoryBase<TEntity, TKey>
    where TEntity : BaseEntity<TKey>
{
    Task<TEntity?> GetByIdAsync(TKey id);
    Task<List<TEntity>> GetListAsync();
    IQueryable<TEntity> GetAll();
    Task AddAsync(TEntity entity);
    void UpdateAsync(TEntity entity);
    void DeleteAsync(TEntity entity);
}
