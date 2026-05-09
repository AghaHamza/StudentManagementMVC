using Microsoft.EntityFrameworkCore;
using MyFirstMVC.Models;

namespace MyFirstMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Your_Connection_String_Here");
            }
        }

        // DbSet represents a table
        public DbSet<Student> Students { get; set; }

        // Optional: Add sample data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Ali", Marks = 85, City = "Rawalpindi" },
                new Student { Id = 2, Name = "Sara", Marks = 92, City = "Islamabad" },
                new Student { Id = 3, Name = "Ahmed", Marks = 58, City = "Lahore" },
                new Student { Id = 4, Name = "Fatima", Marks = 75, City = "Karachi" },
                new Student { Id = 5, Name = "Usman", Marks = 68, City = "Rawalpindi" }
            );
        }
    }
}