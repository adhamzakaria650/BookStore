using BookStore.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;

namespace BookStore.Utilites.Repo
{
    public class Repo<T> :IRepo<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _DbSet;

        public Repo(ApplicationDbContext context, DbSet<T> dbSet)
        {
            _context = context;
            _DbSet = _context.Set<T>();
        }
        public async Task<EntityEntry<T>> AddAsync(T Entity)
        {
            return await _DbSet.AddAsync(Entity);
        }
        public EntityEntry<T> Remove(T Entity)
        {
            return _DbSet.Remove(Entity);
        }
        public void RemoveRange(List<T> Entities)
        {
            _DbSet.RemoveRange(Entities);
        }
        public EntityEntry<T> Update(T Entity)
        {
           return _DbSet.Update(Entity);
        }
        public void UpdateRange(List<T> Entities)
        {
            _DbSet.UpdateRange(Entities);
        }
        public async Task<T> GetOneAsync(Expression<Func<T,bool>>? Condition=null, Expression<Func<T, object>>[]? Includes = null, bool IsTracked = true, int Skip = -1)
        {
            var Entities = _DbSet.AsQueryable();
            if (Condition != null)
            {
                Entities = Entities.Where(Condition);
            }
            if (Includes != null)
            {
                foreach(var include in Includes)
                {
                    Entities = Entities.Include(include);
                }
            }
            if (Skip > -1)
            {
                Entities.Skip(Skip).Take(1);
            }
            if (IsTracked == false)
            {
                Entities = Entities.AsNoTracking();
            }
            return await Entities.FirstOrDefaultAsync();
        }
        public async Task<List<T>> GetAllAsync(Expression<Func<T,bool>>? Condition=null, Expression<Func<T, object>>[]? Includes = null,bool IsTracked = true, int Skip = -1,int Take = -1,Expression<Func<T,object>>? OrderBy = null, bool Asc = true)
        {
            var Entities = _DbSet.AsQueryable();
            if (Condition != null)
            {
                Entities = Entities.Where(Condition);
            }
            if (Includes != null)
            {
                foreach(var include in Includes)
                {
                    Entities = Entities.Include(include);
                }
            }
            if(OrderBy != null&& Asc ==true )
            {
                Entities = Entities.OrderBy(OrderBy);
            }
            else if (OrderBy != null && Asc == false)
            {
                Entities = Entities.OrderByDescending(OrderBy);
            }
            if (Skip > -1 && Take >0)
            {
                Entities.Skip(Skip).Take(Take);
            }
            if (IsTracked == false)
            {
                Entities = Entities.AsNoTracking();
            }
            return await Entities.ToListAsync();
        }
        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
