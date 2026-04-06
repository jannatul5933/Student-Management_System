using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem.Repository
{
    public interface IRepository<T> where T : Base
    {
        T GetById(int id);
        IEnumerable<T> GetAll();
        void Add(T item);
        void Range(IEnumerable<T> items);
        void Update(T item);
        void Delete(int id);
    }
}
