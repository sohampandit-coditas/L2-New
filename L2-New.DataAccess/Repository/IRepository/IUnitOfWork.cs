using System;
using System.Collections.Generic;
using System.Text;

namespace L2_New.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        ICategoryRepository Category { get; }

        ITaskItemRepository TaskItem { get; }

        Task Save();
    }
}
