using StudentManagementSystem.Models;
using StudentManagementSystem.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem.Factory
{
    public class AppFactory : IFactory
    {
        public IRepository<T> CreateRepo<T>() where T : Base
        {
            return new GenericRepository<T>();
        }
    }
}
