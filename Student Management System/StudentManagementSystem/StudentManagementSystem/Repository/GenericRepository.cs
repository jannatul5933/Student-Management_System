using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem.Repository
{
    public class GenericRepository<T> : IRepository<T> where T : Base
    {
        private List<T> data = new List<T>();

        public void Add(T item)
        {
            data.Add(item);
        }

        public void Range(IEnumerable<T> items)
        {
            data.AddRange(items);
        }

        public IEnumerable<T> GetAll()
        {
            return data;
        }

        public T GetById(int id)
        {
            return data.FirstOrDefault(x => x.Id == id);
        }

        public void Update(T item)
        {
            var existing = data.FirstOrDefault(x => x.Id == item.Id);
            if (existing != null)
            {
                data.Remove(existing);
                data.Add(item);
            }
        }

        public void Delete(int id)
        {
            var entity = data.FirstOrDefault(x => x.Id == id);
            if (entity != null)
                data.Remove(entity);
        }
    }
}
