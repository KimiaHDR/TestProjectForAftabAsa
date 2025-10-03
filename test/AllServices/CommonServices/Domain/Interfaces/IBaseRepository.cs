using test.AllServices.CommonServices.Infrastructure.Data.Config;
using System.Linq.Expressions;

namespace test.AllServices.CommonServices.Domain.Interfaces
{
    public interface IBaseRepository<T, KeyType> where T : EntityId<KeyType>
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<List<T>> GetAllAsync(int page, int pageSize);
        Task<List<T>> GetAllAsync(IQueryable<T> query, int page, int pageSize);
        Task<bool> AnyAsync(Expression<Func<T?, bool>> predicate);
        Task<T> GetByIdAsync(KeyType id);
        Task<T> GetByIdAzNoTrackingAsync(KeyType id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(KeyType id);
        Task DeleteAsync(T entity);
        Task SaveChangesAsync();
    }
}
