using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Dtos;

namespace SchoolApp.Services;

public class ReportService(SchoolContext db)
{
    public async Task<List<StudentCourseDto>> GetStudentCoursesAsync(int studentId)
        => await db.Enrollments
            .AsNoTracking()
            .Where(e => e.StudentId == studentId)
            .OrderBy(e => e.Course.Title)
            .Select(e => new StudentCourseDto(e.CourseId, e.Course.Title, e.Course.InstructorName, e.EnrolledAt))
            .ToListAsync();

    public async Task<List<CourseStudentDto>> GetCourseStudentsAsync(int courseId)
        => await db.Enrollments
            .AsNoTracking()
            .Where(e => e.CourseId == courseId)
            .OrderBy(e => e.Student.Name)
            .Select(e => new CourseStudentDto(e.StudentId, e.Student.Name, e.Student.Email, e.EnrolledAt))
            .ToListAsync();

    // GroupBy + Average are translated to SQL (GROUP BY / AVG)
    public async Task<List<CourseAverageDto>> GetAveragePerCourseAsync()
        => await db.Grades
            .AsNoTracking()
            .GroupBy(g => new { g.Enrollment.CourseId, g.Enrollment.Course.Title })
            .OrderBy(group => group.Key.Title)
            .Select(group => new CourseAverageDto(
                group.Key.CourseId,
                group.Key.Title,
                group.Average(g => g.Score)))
            .ToListAsync();
}
