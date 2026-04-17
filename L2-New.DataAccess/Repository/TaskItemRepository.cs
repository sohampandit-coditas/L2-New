using L2_New.DataAccess.Data;
using L2_New.DataAccess.Repository.IRepository;
using L2_New.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace L2_New.DataAccess.Repository
{
    public class TaskItemRepository : Repository<TaskItem>, ITaskItemRepository
    {
        public TaskItemRepository(ApplicationDbContext db) : base(db)
        {
        }

    }
}
