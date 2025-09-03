using Domain.Entities.ActionResponse;
using Domain.Interfaces.Entities;
using Domain.Interfaces.Repositories.Generics;
using System.Linq.Expressions;

namespace Infrastructure.Repositories.Generics;

public class BasicRepository<T> : IGenericRepository<T> where T : class, IBaseEntity
{
    private readonly IGenericRepository<T> _repository;

    public BasicRepository(IGenericRepository<T> genericRepository)
    {
        _repository = genericRepository;
    }

    public async Task<ActionResponse<T>> AddAsync(T entity) => await _repository.AddAsync(entity);
    public async Task<ActionResponse<T>> DeleteAsync(Guid id) => await _repository.DeleteAsync(id);
    public async Task<ActionResponse<T>> RestoreRegisterAsync(Guid id) => await _repository.RestoreRegisterAsync(id);
    public async Task<ActionResponse<T>> GetAsync(Guid id, bool includeDeleteds = true) => await _repository.GetAsync(id, includeDeleteds);
    public async Task<ActionResponse<T>> GetAsync(Expression<Func<T, bool>> predicate) => await _repository.GetAsync(predicate);
    public async Task<ActionResponse<IEnumerable<T>>> GetAsync(bool includeDeleteds = true) => await _repository.GetAsync(includeDeleteds);
    public async Task<ActionResponse<T>> UpdateAsync(T entity) => await _repository.UpdateAsync(entity );

}
