using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Services;

public class CourseService(SchoolContext db)
{
    public async Task<Course> CreateAsync(string title, int maxStudents, string instructorName)
    {
        Validate(title, maxStudents, instructorName);

        var course = new Course { Title = title, MaxStudents = maxStudents, InstructorName = instructorName };
        db.Courses.Add(course);
        await db.SaveChangesAsync();
        return course;
    }

    public async Task<Course?> GetByIdAsync(int id)
        => await db.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

    public async Task<List<Course>> GetAllAsync()
        => await db.Courses.AsNoTracking().ToListAsync();

    public async Task<bool> UpdateAsync(int id, string title, int maxStudents, string instructorName)
    {
        Validate(title, maxStudents, instructorName);

        var course = await db.Courses.FindAsync(id);
        if (course is null) return false;

        var enrolled = await db.Enrollments.CountAsync(e => e.CourseId == id);
        if (maxStudents < enrolled)
            throw new InvalidOperationException($"MaxStudents can't be less than enrolled count ({enrolled}).");

        course.Title = title;
        course.MaxStudents = maxStudents;
        course.InstructorName = instructorName;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var course = await db.Courses.FindAsync(id);
        if (course is null) return false;

        db.Courses.Remove(course);
        await db.SaveChangesAsync();
        return true;
    }

    private static void Validate(string title, int maxStudents, string instructorName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(instructorName);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxStudents);
    }
}
