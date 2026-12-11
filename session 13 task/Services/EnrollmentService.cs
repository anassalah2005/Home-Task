using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Services;

public class EnrollmentService(SchoolContext db)
{
    public async Task<Enrollment> EnrollAsync(int studentId, int courseId)
    {
        // Transaction so the capacity check and the insert happen together
        await using var transaction = await db.Database.BeginTransactionAsync();

        if (!await db.Students.AnyAsync(s => s.Id == studentId))
            throw new InvalidOperationException("Student not found.");

        var course = await db.Courses.FindAsync(courseId)
            ?? throw new InvalidOperationException("Course not found.");

        if (await db.Enrollments.AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId))
            throw new InvalidOperationException("Student is already enrolled in this course.");

        if (await db.Enrollments.CountAsync(e => e.CourseId == courseId) >= course.MaxStudents)
            throw new InvalidOperationException("Course is full.");

        var enrollment = new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrolledAt = DateTime.UtcNow
        };
        db.Enrollments.Add(enrollment);
        await db.SaveChangesAsync();   // the unique index is the final guard
        await transaction.CommitAsync();
        return enrollment;
    }

    public async Task<Grade> AddGradeAsync(int enrollmentId, int score)
    {
        if (score is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(score), "Score must be between 0 and 100.");

        if (!await db.Enrollments.AnyAsync(e => e.Id == enrollmentId))
            throw new InvalidOperationException("Enrollment not found.");

        var grade = new Grade { EnrollmentId = enrollmentId, Score = score, GradedAt = DateTime.UtcNow };
        db.Grades.Add(grade);
        await db.SaveChangesAsync();
        return grade;
    }
}
