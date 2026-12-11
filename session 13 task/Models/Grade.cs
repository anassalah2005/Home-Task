namespace SchoolApp.Models;

public class Grade
{
    public int Id { get; set; }
    public int EnrollmentId { get; set; }
    public Enrollment Enrollment { get; set; } = null!;
    public int Score { get; set; }
    public DateTime GradedAt { get; set; }
}
