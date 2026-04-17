using L2_New.DataAccess.Data;
using L2_New.DataAccess.Repository.IRepository;
using L2_New.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace L2_New.DataAccess.Repository
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
            private ApplicationDbContext _db;
            public CategoryRepository(ApplicationDbContext db) : base(db)
            {
                _db = db;
            }


        public IEnumerable<Category> GetAll(System.Linq.Expressions.Expression<Func<Category, bool>>? filter = null, string? includeProperties = null)
        {
            return base.GetAll(filter, includeProperties);
        }

        public void Update(Category obj)
        {
            _db.Categories.Update(obj);
        }

    }
}

