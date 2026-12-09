using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace KnowLedgeAcademy.Models
{
    internal class Instructor
    {
        public int InstructorId { get; set; }

        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        
        public List<Course> Courses { get; set; }
    }
}
