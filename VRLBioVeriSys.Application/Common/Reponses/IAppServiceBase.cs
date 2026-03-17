using VRLBioVeriSys.Domain.Shared.Common.BaseEntity;

namespace VRLBioVeriSys.Application.Configurations.GenericServices;

public interface IAppServiceBase<TEntity, TKey>
    where TEntity : BaseEntity<TKey>
{
    Task<TEntity?> GetByIdAsync(TKey id);
    Task<IEnumerable<TEntity>> GetListAsync();
    Task<TKey> CreateAsync(TEntity dto);
    Task UpdateAsync(TEntity dto);
    Task DeleteAsync(TEntity dto);
    Task DeleteAsync(TKey id);
}