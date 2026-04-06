using StudentManagementSystem.Models;
using StudentManagementSystem.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem.Factory
{
    public interface IFactory
    {
        IRepository<T> CreateRepo<T>() where T : Base;
    }
}
