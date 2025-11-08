using GroupProjectBusiness;
using GroupProjectBusiness.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DataAcess.DAOs
{
    public class GenericDAO<T> where T : class
    {
        protected readonly Testpe1Context _context;
        protected readonly DbSet<T> _dbSet;

        public GenericDAO(Testpe1Context context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public virtual async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        //public virtual async Task<List<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
        //{
        //    IQueryable<T> query = _dbSet;

        //    if (includes != null)
        //    {
        //        foreach (var include in includes)
        //        {
        //            query = query.Include(include);
        //        }
        //    }

        //    return await query.ToListAsync();
        //}

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task<T> UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _dbSet.FindAsync(id);
                if (entity == null)
                    return false;

                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex)
            {
                Console.Error.WriteLine($"Constraint error in deleting or not exist: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"An unexpected error occurred: {ex.Message}");
                return false;
            }
        }

        public virtual async Task<T?> FindOneAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate);
        }

        public virtual IQueryable<T> Query(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            if (includes != null)
            {
                foreach (var eagerEntity in includes)
                {
                    query = query.Include(eagerEntity);
                }
            }
            return query;
        }

        public virtual IQueryable<T> Find(params Expression<Func<T, bool>>[] predicates)
        {
            IQueryable<T> query = _dbSet;
            foreach (var prep in predicates)
            {
                query = query.Where(prep);
            }
            return query;
        }
    }
}
