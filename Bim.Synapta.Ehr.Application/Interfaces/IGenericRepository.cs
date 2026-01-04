using Bim.Synapta.Ehr.Contracts.Specifications;

namespace Bim.Synapta.Ehr.Application.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(object id);
        Task<IReadOnlyList<TResult>> ListAsync<TResult>(Specification<T, TResult> spec);
        Task<int> CountAsync<TResult>(Specification<T, TResult> spec);
        Task AddAsync(T entity);
        Task AddRangeAsync(List<T> entities);
        Task UpdateAsync(T entity);
        Task UpdateRangeAsync(List<T> entities);

    }
}
