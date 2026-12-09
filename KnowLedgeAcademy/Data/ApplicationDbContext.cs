using KnowLedgeAcademy.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace KnowLedgeAcademy.Data
{
    internal class ApplicationDbContext : DbContext
    {
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Cources { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Data Source=.;DataBase=KnowLedgeAcademy;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Instructor>(entity =>
            {
                entity.HasKey(i => i.InstructorId);
                entity.Property(i => i.InstructorId).ValueGeneratedNever();
                entity.Property(i => i.Name).HasColumnType("varchar(100)").IsRequired();
                entity.Property(i => i.Email).HasColumnType("varchar(150)").IsRequired();
            });
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(c => c.CourseId);
                entity.Property(c => c.CourseId).ValueGeneratedNever();
                entity.HasOne(c => c.Instructor).WithMany(i => i.Courses).HasForeignKey(c => c.InstructorId).OnDelete(DeleteBehavior.Restrict);                      
                entity.Property(c => c.Title).HasColumnType("varchar(100)").IsRequired();
                entity.Property(c => c.Price).HasPrecision(10, 2).IsRequired();
                
            });
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.StudentId);
                entity.Property(s => s.StudentId).ValueGeneratedNever();
                entity.Property(s => s.Name).HasColumnType("varchar(100)").IsRequired();
            });

            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => new { e.StudentId, e.CourseId });
                entity.Property(e => e.EnrolledDate).HasColumnType("date").IsRequired();
                entity.Property(e => e.Grade).HasPrecision(4, 1);
                entity.HasOne(e => e.Student).WithMany(s => s.Enrollments).HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Course).WithMany(c => c.Enrollments).HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Cascade);
            });

        }
    }
}
