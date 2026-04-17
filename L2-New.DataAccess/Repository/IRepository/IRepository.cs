using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace L2_New.DataAccess.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        public IEnumerable<T> GetAll(Expression<Func<T, bool>>? filter = null, string includeProperties=null);
        T Get(Expression<Func<T, bool>> filter, string? includeProperties = null, bool tracked = false);

        void Add(T entity); 
        void Update(T entity);
        void Remove(T entity);
    }
}
