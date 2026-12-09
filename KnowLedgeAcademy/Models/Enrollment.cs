using System;
using System.Collections.Generic;
using System.Text;

namespace KnowLedgeAcademy.Models
{
    internal class Enrollment
    {
        public DateOnly EnrolledDate { get; set; }

        public decimal? Grade { get; set; }

        public int StudentId { get; set; }

        public Student Student { get; set; }

        public int CourseId { get; set; }

        public Course Course { get; set; }
    }
}
