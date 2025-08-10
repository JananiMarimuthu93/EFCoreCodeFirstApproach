using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WebApplication2.Models
{
    // 1. Inherit from base class DbContext to perform database operations.
    public class CourseContext : DbContext
    {
        public CourseContext()
        {
        }

        // Called during execution
        public CourseContext(DbContextOptions<CourseContext> options) : base(options)
        {
        }

        // List of Courses for Course entity referred to as DbSet
        public DbSet<Course> Courses { get; set; }

        public DbSet<Category> Categories { get; set; }

        // Uncomment and configure this method if you want to setup your DB connection here
        /*
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=KDJ-LAPTOP\\SQLEXPRESS;database=kanini;Integrated Security=True;TrustServerCertificate=True;");
        }
        */
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>()
                .Property(c => c.CoursePrice)
                .HasColumnType("decimal(18,2)"); // Adjust precision/scale as needed
        }

    }
}

