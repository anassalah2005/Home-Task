using Microsoft.EntityFrameworkCore;
using SchoolApp.Models;

namespace SchoolApp.Data;

public class SchoolContext : DbContext
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Grade> Grades => Set<Grade>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=school.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(e =>
        {
            e.Property(s => s.Name).HasMaxLength(100);
            e.Property(s => s.Email).HasMaxLength(200);
        });

        modelBuilder.Entity<Course>(e =>
        {
            e.Property(c => c.Title).HasMaxLength(150);
            e.Property(c => c.InstructorName).HasMaxLength(100);
        });

        // A student can't be enrolled in the same course twice
        modelBuilder.Entity<Enrollment>()
            .HasIndex(en => new { en.StudentId, en.CourseId })
            .IsUnique();

        modelBuilder.Entity<Grade>()
            .ToTable(t => t.HasCheckConstraint("CK_Grade_Score", "Score >= 0 AND Score <= 100"));
    }
}
