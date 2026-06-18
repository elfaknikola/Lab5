using Lab5Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab5Api.Data
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        public DbSet<Exam> Exams { get; set; }

        public DbSet<PassedExam> PassedExams { get; set; }
    }
}
