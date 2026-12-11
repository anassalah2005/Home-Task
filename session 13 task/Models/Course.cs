namespace SchoolApp.Models;

public class Course
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public int MaxStudents { get; set; }
    public required string InstructorName { get; set; }
    public List<Enrollment> Enrollments { get; set; } = new();
}
