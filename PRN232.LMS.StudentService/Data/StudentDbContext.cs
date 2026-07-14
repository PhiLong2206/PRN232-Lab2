using Microsoft.EntityFrameworkCore;
using PRN232.LMS.StudentService.Entities;
using System;
using System.Collections.Generic;

namespace PRN232.LMS.StudentService.Data;

public class StudentDbContext : DbContext
{
    public StudentDbContext(DbContextOptions<StudentDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var students = new List<Student>();
        for (int i = 1; i <= 50; i++)
        {
            students.Add(new Student
            {
                StudentId = i,
                FullName = $"Nguyen Van {i}",
                Email = $"student{i}@gmail.com",
                DateOfBirth = new DateTime(2003, ((i - 1) % 12) + 1, ((i - 1) % 28) + 1)
            });
        }

        modelBuilder.Entity<Student>().HasData(students);
    }
}
