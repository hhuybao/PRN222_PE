using DataAcess.DAOs;
using GroupProjectRepositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GroupProjectRepositories.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly GenericDAO<T> _dao;

        public GenericRepository(GenericDAO<T> dao)
        {
            _dao = dao;
        }

        public async Task<List<T>> GetAllAsync() => await _dao.GetAllAsync();

        public async Task<T?> GetByIdAsync(int id) => await _dao.GetByIdAsync(id);

        public async Task<T> AddAsync(T entity) => await _dao.AddAsync(entity);

        public async Task<T> UpdateAsync(T entity) => await _dao.UpdateAsync(entity);

        public async Task<bool> DeleteAsync(int id) => await _dao.DeleteAsync(id);

        public virtual async Task<T?> FindOneAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dao.FindOneAsync(predicate);
        }

        public virtual IQueryable<T> Query(params Expression<Func<T, object>>[] includes)
        {
            return _dao.Query(includes);
        }

        public virtual IQueryable<T> Find(params Expression<Func<T, bool>>[] predicates)
        {
            return _dao.Find(predicates);
        }
    }
}
