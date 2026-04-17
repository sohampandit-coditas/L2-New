using L2_New.DataAccess.Data;
using L2_New.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace L2_New.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        public ICategoryRepository Category { get; private set;  }

        public ITaskItemRepository TaskItem { get; private set; }

        private ApplicationDbContext _db;

        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            Category = new CategoryRepository(_db);
            TaskItem = new TaskItemRepository(_db);
        }
        public async Task Save()
        {
            await _db.SaveChangesAsync();
        }
    }
}
