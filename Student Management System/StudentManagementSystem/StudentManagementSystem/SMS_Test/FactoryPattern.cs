using StudentManagementSystem.Factory;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repository;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem.SMS_Test
{
    public class AppTest
    {
        private IFactory factory;

        public AppTest(IFactory factory)
        {
            this.factory = factory;
        }

        public void Run()
        {

            IRepository<Student> studentRepo = factory.CreateRepo<Student>();

            studentRepo.Range(new Student[]
            {
                new Student{ Id=1, Name="Rahim", Age=21},
                new Student{ Id=2, Name="Rana", Age=22},
                new Student{ Id=3, Name="Sakib", Age=20},
                new Student{ Id=4, Name="Afrah", Age=24},
                new Student{ Id=5, Name="Arifa", Age=25}
            });

            Console.WriteLine("=== All Students ===");
            studentRepo.GetAll()
                .ToList()
                .ForEach(s => Console.WriteLine($"Id:{s.Id}, Name:{s.Name}, Age:{s.Age}"));

            var st = studentRepo.GetById(4);
            st.Name = "Updated Karim";
            studentRepo.Update(st);

            Console.WriteLine("\n=== After Update ===");
            studentRepo.GetAll().ToList()
                .ForEach(s => Console.WriteLine($"Id:{s.Id}, Name:{s.Name}, Age:{s.Age}"));

            studentRepo.Delete(1);

            Console.WriteLine("\n=== After Delete ===");
            studentRepo.GetAll().ToList()
                .ForEach(s => Console.WriteLine($"Id:{s.Id}, Name:{s.Name}"));

            IRepository<Course> courseRepo = factory.CreateRepo<Course>();

            courseRepo.Range(new Course[]
            {
                new Course{ Id=1, Title="C#", Credit=3},
                new Course{ Id=2, Title="Database", Credit=4},
                new Course{ Id=3, Title="Web Design", Credit=3}
            });

            Console.WriteLine("\n=== Courses ===");
            courseRepo.GetAll().ToList()
                .ForEach(c => Console.WriteLine($"Id:{c.Id}, Title:{c.Title}, Credit:{c.Credit}"));

            IRepository<Enrollment> enrollRepo = factory.CreateRepo<Enrollment>();

            enrollRepo.Add(new Enrollment { Id = 1, StudentId = 2, CourseId = 1 });

            Console.WriteLine("\n=== Enrollment ===");
            enrollRepo.GetAll().ToList()
                .ForEach(e => Console.WriteLine($"Id:{e.Id}, StudentId:{e.StudentId}, CourseId:{e.CourseId}"));
        }
    }
}

