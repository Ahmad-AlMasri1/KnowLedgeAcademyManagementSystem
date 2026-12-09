using System;
using System.Collections.Generic;
using System.Text;

namespace KnowLedgeAcademy.Models
{
    internal class Student
    {
        public int StudentId { get; set; }

        public string Name { get; set; }

        public int Age { get; set; }

        public List<Enrollment> Enrollments { get; set; }
    }
}
