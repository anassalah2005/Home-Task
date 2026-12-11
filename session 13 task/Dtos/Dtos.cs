namespace SchoolApp.Dtos;

public record StudentCourseDto(int CourseId, string Title, string InstructorName, DateTime EnrolledAt);
public record CourseStudentDto(int StudentId, string Name, string Email, DateTime EnrolledAt);
public record CourseAverageDto(int CourseId, string Title, double AverageScore);
