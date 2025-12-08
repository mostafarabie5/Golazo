using Golazo.Backend.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Golazo.Backend.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;

        public Repository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<T?> FindOneAsync(Expression<Func<T, bool>> predicate, bool tracking = false, params Expression<Func<T, object>>[]? includes)
        {
            IQueryable<T> query = _context.Set<T>().Where(predicate);

            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            if (!tracking)
                query = query.AsNoTracking();
            return await query.FirstOrDefaultAsync();
        }
        public async Task<List<T>> GetAllAsync(
            Expression<Func<T, bool>>? predicate = null,
            bool tracking = false,
            int? page = null,
            int? count = null,
            Expression<Func<T, object>>? orderBy = null,
            bool descending = false,
            List<Expression<Func<T, object>>>? thenByList = null,
            List<bool>? thenByDirection = null,
            params Expression<Func<T, object>>[]? includes
            )
        {
            IQueryable<T> query = _context.Set<T>();

            if (!tracking)
                query = query.AsNoTracking();

            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            if (predicate != null)
                query = query.Where(predicate);

            if (orderBy != null)
            {
                IOrderedQueryable<T> orderedQuery = descending
                    ? query.OrderByDescending(orderBy)
                    : query.OrderBy(orderBy);

                if (thenByList != null)
                {
                    for (int i = 0; i < thenByList.Count; i++)
                    {
                        var thenByExpression = thenByList[i];
                        var thenByDesc = thenByDirection != null && i < thenByDirection.Count
                            ? thenByDirection[i]
                            : descending;

                        orderedQuery = thenByDesc
                            ? orderedQuery.ThenByDescending(thenByExpression)
                            : orderedQuery.ThenBy(thenByExpression);
                    }
                }
                query = orderedQuery;
            }

            if (page.HasValue && count.HasValue)
            {
                query = query.Skip((page.Value - 1) * count.Value).Take(count.Value);
            }
            return await query.ToListAsync();
        }
        public async Task<bool> ExistAsync(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>().AnyAsync(predicate);
        }
        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }
        public async Task AddRangeAsync(List<T> entities)
        {
            await _context.Set<T>().AddRangeAsync(entities);
        }
        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }
        public async Task<int> GetCount(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>().Where(predicate).CountAsync();
        }
        public async Task DeleteAsync(Expression<Func<T, bool>> predicate)
        {
            await _context.Set<T>().Where(predicate).ExecuteDeleteAsync();
        }
        public void DeleteAsync(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        public async Task<T?> GetById(Guid id)
        {
            return await _context.Set<T>().FindAsync(id);
        }
    }
}
