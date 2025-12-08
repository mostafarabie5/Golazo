using System.Linq.Expressions;

namespace Golazo.Backend.Domain.Interfaces
{
    public interface IRepository<T> where T : class
    {
        public Task<T?> FindOneAsync(Expression<Func<T, bool>> predicate, bool tracking = false, params Expression<Func<T, object>>[]? includes);
        public Task<List<T>> GetAllAsync(
            Expression<Func<T, bool>>? predicate = null,
            bool tracking = false,
            int? page = null,
            int? count = null,
            Expression<Func<T, object>>? orderBy = null,
            bool descending = false,
            List<Expression<Func<T, object>>>? thenByList = null,
            List<bool>? thenByDirection = null,
            params Expression<Func<T, object>>[]? includes
            );
        public Task<bool> ExistAsync(Expression<Func<T, bool>> predicate);
        public Task AddAsync(T entity);
        public Task AddRangeAsync(List<T> entities);
        public void Update(T entity);
        Task<int> GetCount(Expression<Func<T, bool>> predicate);
        Task DeleteAsync(Expression<Func<T, bool>> predicate);
        void DeleteAsync(T entity);
        Task<T?> GetById(Guid id);
    }
}
