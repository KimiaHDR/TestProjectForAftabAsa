using test.AllServices.CommonServices.Application.Contracts.Validators;
using test.AllServices.CommonServices.Domain.Interfaces;
using test.AllServices.CommonServices.Infrastructure.Data.Config;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using test.DBContext;

namespace test.AllServices.CommonServices.Infrastructure.Data.Repositories
{
    public class BaseRepository<T, KeyType> : IBaseRepository<T, KeyType> where T : EntityId<KeyType>
    {
        protected readonly DBTestProject _db;
        protected readonly IHostApplicationLifetime _hostApplicationLifetime;
        protected DbSet<T> _dbSet;
        protected readonly string _serviceMessageLanguage;


        public BaseRepository(DBTestProject db, IHostApplicationLifetime hostApplicationLifetime, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _hostApplicationLifetime = hostApplicationLifetime;
            _serviceMessageLanguage = Language.fa_IR;
           // _serviceMessageLanguage = httpContextAccessor.HttpContext.Features.Get<IRequestCultureFeature>().RequestCulture.Culture.Name;
            _dbSet = _db.Set<T>();
        }
        //public async Task SaveChangesAsync()
        //{
        //    await _databaseContext.SaveChangesAsync(_hostApplicationLifetime.ApplicationStopping);
        //}
        //public void Attach<T>(T entity) where T : class
        //{
        //    _databaseContext.Attach(entity);
        //}


        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.AsNoTracking().ToListAsync();
        }

        public async Task<List<T>> GetAllAsync(int page, int pageSize)
        {
            return await _dbSet.Skip((page - 1) * pageSize).Take(page * pageSize).AsNoTracking().ToListAsync();
        }

        public async Task<List<T>> GetAllAsync(IQueryable<T> query, int page, int pageSize)
        {
            return await query.Skip((page - 1) * pageSize).Take(page * pageSize).AsNoTracking().ToListAsync();
        }

        public async Task<T?> GetByIdAsync(KeyType id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<T?> GetByIdAzNoTrackingAsync(KeyType id)
        {
            return await _dbSet.Where(c => c.Id.Equals(id)).AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AnyAsync(predicate);
        }

        public async Task AddAsync(T entity)
        {
             _dbSet.Add(entity);
            await SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Attach(entity);
            _db.Entry(entity).State = EntityState.Modified;
            await SaveChangesAsync();
        }

        public async Task DeleteAsync(KeyType id)
        {
            T entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            try
            {
                await _db.SaveChangesAsync(_hostApplicationLifetime.ApplicationStopping);
            }
            catch (Exception ex)
            {
                // TODO:check error
                throw ex;
            }
        }
        public void Attach<T>(T entity) where T : class
        {
            _db.Attach(entity);
        }
    }
}
