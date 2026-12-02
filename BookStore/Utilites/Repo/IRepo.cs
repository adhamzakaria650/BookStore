using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;

namespace BookStore.Utilites.Repo
{
    public interface IRepo<T> where T:class
    {
        Task<EntityEntry<T>> AddAsync(T Entity);
        EntityEntry<T> Remove(T Entity);
        void RemoveRange(List<T> Entities);
        EntityEntry<T> Update(T Entity);
        void UpdateRange(List<T> Entities);
        Task<T> GetOneAsync(Expression<Func<T, bool>>? Condition = null, Expression<Func<T, object>>[]? Includes = null,  bool IsTracked = true, int Skip = -1);
        Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? Condition = null, Expression<Func<T, object>>[]? Includes = null,  bool IsTracked = true, int Skip = -1, int Take = -1, Expression<Func<T, object>>? OrderBy = null, bool Asc = true);
        Task<int> SaveAsync();
    }
}