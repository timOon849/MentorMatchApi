using MentorMatchApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MentorMatchApi.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<User> User { get; set; }
        public DbSet<Direction> Direction { get; set; }
        public DbSet<Coach> Coach { get; set; }
        public DbSet<Student> Student { get; set; }
        public DbSet<Test> Test { get; set; }
        public DbSet<Question> Question { get; set; }
        public DbSet<Answer> Answer { get; set; }
        public DbSet<StudentTestResult> StudentTestResult { get; set; }

    }
}