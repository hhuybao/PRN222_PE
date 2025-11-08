using GroupProjectRepositories.Interfaces;
using GroupProjectServices.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GroupProjectServices.Services
{
    public class GenericService<T> : IGenericService<T> where T : class
    {
        protected readonly IGenericRepository<T> _repo;

        public GenericService(IGenericRepository<T> repo)
        {
            _repo = repo;
        }

        public async Task<List<T>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<T?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);

        public async Task<T> AddAsync(T entity) => await _repo.AddAsync(entity);

        public async Task<T> UpdateAsync(T entity) => await _repo.UpdateAsync(entity);

        public async Task<bool> DeleteAsync(int id) => await _repo.DeleteAsync(id);

        public virtual async Task<T?> FindOneAsync(Expression<Func<T, bool>> predicate)
        {
            return await _repo.FindOneAsync(predicate);
        }

        public virtual IQueryable<T> Query(params Expression<Func<T, object>>[] includes)
        {
            return _repo.Query(includes);
        }

        public virtual IQueryable<T> Find(params Expression<Func<T, bool>>[] predicates)
        {
            return _repo.Find(predicates);
        }
    }
}
