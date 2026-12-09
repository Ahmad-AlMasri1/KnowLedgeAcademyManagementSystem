using KnowLedgeAcademy.Data;
using KnowLedgeAcademy.Models;
using Microsoft.EntityFrameworkCore;

namespace KnowLedgeAcademy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new ApplicationDbContext();

            //AddData(context);

            //RaisePrice(context, 70);

            //SetGrade(context, 101, 70, 90.5m);

            //RemoveEnrollment(context, 100, 71);

            //RemoveStudent(context, 102);

            //DisplayInstructorsWithCourses(context);

            //DisplayEnrollments(context);

            //DisplayCoursesWithPriceGreaterThan(context, 200m);

            //DisplayCoursesOrderedByDuration(context);

            //DisplayStudentsOrderedByNameAndLessThanAge(context, 25);

            //DisplayCoursesToInstructor(context, 10);

        }
        static void AddData(ApplicationDbContext context)
        {
            context.Instructors.AddRange(
                new Instructor { InstructorId = 10, Name = "Ahmad Almasri", Email = "ahmad.almasri@knowledgeacademy.com" },
                new Instructor { InstructorId = 11, Name = "Jessy Emad", Email = "jessy.emad@knowledgeacademy.com" }
            );

            context.Courses.AddRange(
                new Course { CourseId = 70, Title = "C# Fundamentals", Price = 150m, Duration = 30, InstructorId = 10 },
                new Course { CourseId = 71, Title = "ASP.NET Core Web API", Price = 300m, Duration = 45, InstructorId = 10 },
                new Course { CourseId = 72, Title = "SQL Server Essentials", Price = 200m, Duration = 25, InstructorId = 11 },
                new Course { CourseId = 73, Title = "Web Development with React", Price = 350m, Duration = 40, InstructorId = 11 }
            );

            context.Students.AddRange(
                new Student { StudentId = 100, Name = "Omar Khalil", Age = 21 },
                new Student { StudentId = 101, Name = "Lina Haddad", Age = 23 },
                new Student { StudentId = 102, Name = "Sami Nasser", Age = 27 }
            );

            context.Enrollments.AddRange(
                new Enrollment { StudentId = 100, CourseId = 70, EnrolledDate = new DateOnly(2026, 1, 10) },
                new Enrollment { StudentId = 100, CourseId = 71, EnrolledDate = new DateOnly(2026, 2, 5) },
                new Enrollment { StudentId = 100, CourseId = 72, EnrolledDate = new DateOnly(2026, 3, 1) },
                new Enrollment { StudentId = 101, CourseId = 70, EnrolledDate = new DateOnly(2026, 1, 15) },
                new Enrollment { StudentId = 101, CourseId = 73, EnrolledDate = new DateOnly(2026, 2, 20) },
                new Enrollment { StudentId = 102, CourseId = 72, EnrolledDate = new DateOnly(2026, 3, 12) }
            );

            context.SaveChanges();
        }

        static void RaisePrice(ApplicationDbContext context, int courseId)
        {
            var course = context.Courses.Find(courseId);
            if (course != null)
            {
                course.Price *= 1.2m;
                context.SaveChanges();
                Console.WriteLine($"Price for course with ID {courseId} has been raised to {course.Price}");
            }
            else
            {
                Console.WriteLine($"Course with ID {courseId} not found.");
            }
        }

        static void SetGrade(ApplicationDbContext context , int studentId, int courseId, decimal grade)
        {
            var enrollment = context.Enrollments.Find(studentId, courseId);
            if(enrollment != null)
            {
                enrollment.Grade = grade;
                context.SaveChanges();
                Console.WriteLine($"Grade for student with ID {studentId} in course with ID {courseId} has been set to {grade}");
            }
            else
            {
                Console.WriteLine($"Enrollment for student with ID {studentId} in course with ID {courseId} not found.");
            }
        }

        static void RemoveEnrollment(ApplicationDbContext context, int studentId, int courseId)
        {
            var enrollment = context.Enrollments.Find(studentId, courseId);

            if(enrollment != null)
            {
                context.Enrollments.Remove(enrollment);
                context.SaveChanges();
                Console.WriteLine($"Enrollment for student with ID {studentId} in course with ID {courseId} has been removed.");
            }
            else
            {
                Console.WriteLine($"Enrollment for student with ID {studentId} in course with ID {courseId} not found.");
            }
        }

        static void RemoveStudent(ApplicationDbContext context, int studentId)
        {
            var student = context.Students.Find(studentId);
            if(student != null)
            {
                context.Students.Remove(student);
                var enrollments = context.Enrollments.Where(e => e.StudentId == studentId).ToList();
                context.Enrollments.RemoveRange(enrollments);
                context.SaveChanges();
                Console.WriteLine($"Student with ID {studentId} has been removed.");
            }
            else
            {
                Console.WriteLine($"Student with ID {studentId} not found.");
            }
        }

        static void DisplayInstructorsWithCourses(ApplicationDbContext context)
        {
            var result = context.Instructors.Include(i => i.Courses).ToList();
            foreach (var instructor in result)
            {
                Console.WriteLine($"Instructor: {instructor.Name} ({instructor.Email})");
                foreach (var course in instructor.Courses)
                {
                    Console.WriteLine($"\tCourse: {course.Title}, Price: {course.Price}, Duration: {course.Duration} hours");
                }
            }
        }

        static void DisplayEnrollments(ApplicationDbContext context)
        {
            var result = context.Enrollments.Include(e => e.Student).Include(e => e.Course).ToList();
            foreach (var enrollment in result)
            {
                Console.WriteLine($"Student: {enrollment.Student.Name}, Course: {enrollment.Course.Title}, Enrolled Date: {enrollment.EnrolledDate}");
            }
        }

        static void DisplayCoursesWithPriceGreaterThan(ApplicationDbContext context, decimal price)
        {
            if(price > 0)
            {
                var result = context.Courses.Where(c => c.Price > price).Select(c => new { c.Title, c.Price }).ToList();
                foreach(var course in result)
                {
                    Console.WriteLine($"Course: {course.Title}, Price: {course.Price}");
                }
            }
            else
            {
                Console.WriteLine("Price must be greater than 0.");
            }
        }

        static void DisplayCoursesOrderedByDuration(ApplicationDbContext context)
        {
            var result = context.Courses.OrderBy(c => c.Duration).ToList();
            foreach (var course in result)
            {
                Console.WriteLine($"IdCourse: {course.CourseId}, Title: {course.Title}, Duration: {course.Duration} hours, Price: {course.Price}, InstructorId: {course.InstructorId}");
            }
        }

        static void DisplayStudentsOrderedByNameAndLessThanAge(ApplicationDbContext context, int age)
        {
            if(age > 0)
            {
                var result = context.Students.Where(s => s.Age < age).OrderBy(s => s.Name).Select(s => new { s.Name, s.Age }).ToList();
                foreach (var student in result)
                {
                    Console.WriteLine($"Student: {student.Name}, Age: {student.Age}");
                }
            }
            else
            {
                Console.WriteLine("Age must be greater than 0.");
            }
        }

        static void DisplayCoursesToInstructor(ApplicationDbContext context, int instructorId)
        {
            if(instructorId > 0)
            {
                var instructor = context.Instructors.Find(instructorId);
                if (instructor != null)
                {
                    Console.WriteLine($"Courses taught by Instructor: {instructor.Name} ({instructor.Email})");
                    var result = context.Courses.Where(c => c.InstructorId == instructorId).Select(c => new { c.CourseId, c.Title, c.Price }).ToList();

                    foreach (var course in result)
                    {
                        Console.WriteLine($"CourseId: {course.CourseId}, Course: {course.Title}, Price: {course.Price}");
                    }
                }
                else
                {
                    Console.WriteLine($"Instructor with ID {instructorId} not found.");
                }
            }
            else
            {
                Console.WriteLine("Instructor ID must be greater than 0.");
            }
            
        }
    }
}
