using Bim.Synapta.Ehr.Application.Interfaces;
using Bim.Synapta.Ehr.Contracts.Specifications;
using Bim.Synapta.Ehr.Infrastructure.Persistence.Configurations.DbContexts.Emr;
using Microsoft.EntityFrameworkCore;

namespace Bim.Synapta.Ehr.Infrastructure.Repositories
{
    

    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly TenantDbContext _context;
        public GenericRepository(TenantDbContext context) => _context = context;


        public async Task<T?> GetByIdAsync(object id) => await _context.Set<T>().FindAsync(id);
        public async Task<IReadOnlyList<TResult>> ListAsync<TResult>(Specification<T, TResult> spec) => await SpecificationEvaluator.GetQuery(_context.Set<T>().AsQueryable(), spec).ToListAsync();
        public async Task<int> CountAsync<TResult>(Specification<T, TResult> spec)
        {
            var baseSpec = new Specification<T, T>();
            if (spec.Criteria != null) baseSpec.AddCriteria(spec.Criteria);
            foreach (var f in spec.Filters) baseSpec.AddFilter(f);
            return await SpecificationEvaluator.GetQuery(_context.Set<T>().AsQueryable(), baseSpec).CountAsync();
        }
        public async Task AddAsync(T entity) { await _context.Set<T>().AddAsync(entity); await _context.SaveChangesAsync(); }
        public async Task AddRangeAsync(List<T> entities) { await _context.Set<T>().AddRangeAsync(entities); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(T entity) { _context.Set<T>().Update(entity); await _context.SaveChangesAsync(); }
        public async Task UpdateRangeAsync(List<T> entities) { _context.Set<T>().UpdateRange(entities); await _context.SaveChangesAsync(); }
    }
}
