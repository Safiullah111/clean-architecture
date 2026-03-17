using Microsoft.EntityFrameworkCore;
using VRLBioVeriSys.Domain.Configurations.GenericRepository;
using VRLBioVeriSys.Domain.Shared.Common.BaseEntity;

namespace VRLBioVeriSys.Application.Configurations.GenericServices;

public abstract class AppServiceBase<TEntity, TKey> : IAppServiceBase<TEntity, TKey>
    where TEntity : BaseEntity<TKey>
{
    private readonly IRepositoryBase<TEntity, TKey> _repository;

    protected AppServiceBase(IRepositoryBase<TEntity, TKey> repository)
    {
        _repository = repository;
    }

    public virtual async Task<TEntity?> GetByIdAsync(TKey id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public virtual async Task<IEnumerable<TEntity>> GetListAsync()
    {
        return await _repository.GetListAsync();
    }

    public virtual async Task<TKey> CreateAsync(TEntity dto)
    {
        await _repository.AddAsync(dto);
        // Do not save here; assume UnitOfWork handles SaveChanges
        return dto.Id;
    }

    public virtual Task UpdateAsync(TEntity dto)
    {
        _repository.UpdateAsync(dto);
        return Task.CompletedTask;
    }

    public virtual Task DeleteAsync(TEntity dto)
    {
        _repository.DeleteAsync(dto);
        return Task.CompletedTask;
    }

    public virtual async Task DeleteAsync(TKey id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity != null)
            _repository.DeleteAsync(entity);
    }
}