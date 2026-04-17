using L2_New.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace L2_New.DataAccess.Repository.IRepository
{
    public interface ICategoryRepository : IRepository<Category>
    {
        void Update(Category obj);
    }
}
