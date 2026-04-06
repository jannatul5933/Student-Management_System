using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem.Models
{
    public class Enrollment : Base
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
    }
}
