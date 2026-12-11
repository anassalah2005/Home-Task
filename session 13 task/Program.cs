using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Services;

await using var db = new SchoolContext();

if (!db.Database.GetMigrations().Any())
{
    Console.WriteLine("No migrations found. Run: dotnet ef migrations add InitialCreate");
    return;
}

// Demo only: start with a clean database on every run
await db.Database.EnsureDeletedAsync();
await db.Database.MigrateAsync();

var students = new StudentService(db);
var courses = new CourseService(db);
var enrollments = new EnrollmentService(db);
var reports = new ReportService(db);

// CRUD
var ahmed = await students.CreateAsync("Ahmed", "ahmed@test.com", new DateOnly(2002, 5, 10));
var sara = await students.CreateAsync("Sara", "sara@test.com", new DateOnly(2003, 1, 20));
var omar = await students.CreateAsync("Omar", "omar@test.com", new DateOnly(2001, 9, 3));

var csharp = await courses.CreateAsync("C# Basics", 2, "Dr. Mona");
var sql = await courses.CreateAsync("SQL", 10, "Dr. Ali");

await students.UpdateAsync(ahmed.Id, "Ahmed Hassan", "ahmed@test.com", ahmed.DateOfBirth);
await courses.UpdateAsync(sql.Id, "SQL Fundamentals", 15, "Dr. Ali");
Console.WriteLine($"Updated student: {(await students.GetByIdAsync(ahmed.Id))?.Name}");

// Enrollment
var e1 = await enrollments.EnrollAsync(ahmed.Id, csharp.Id);
var e2 = await enrollments.EnrollAsync(sara.Id, csharp.Id);
var e3 = await enrollments.EnrollAsync(ahmed.Id, sql.Id);

await TryAsync(() => enrollments.EnrollAsync(ahmed.Id, csharp.Id));  // duplicate
await TryAsync(() => enrollments.EnrollAsync(omar.Id, csharp.Id));   // course full

// Grades
await enrollments.AddGradeAsync(e1.Id, 90);
await enrollments.AddGradeAsync(e2.Id, 75);
await enrollments.AddGradeAsync(e3.Id, 88);
await TryAsync(() => enrollments.AddGradeAsync(e1.Id, 150));         // invalid score

// Read for display
Console.WriteLine("\nAhmed's courses:");
foreach (var c in await reports.GetStudentCoursesAsync(ahmed.Id))
    Console.WriteLine($"  {c.Title} - {c.InstructorName}");

Console.WriteLine("\nStudents in C# Basics:");
foreach (var s in await reports.GetCourseStudentsAsync(csharp.Id))
    Console.WriteLine($"  {s.Name} - {s.Email}");

Console.WriteLine("\nAverage score per course:");
foreach (var a in await reports.GetAveragePerCourseAsync())
    Console.WriteLine($"  {a.Title}: {a.AverageScore:F2}");

// Delete
Console.WriteLine($"\nOmar deleted: {await students.DeleteAsync(omar.Id)}");
var temp = await courses.CreateAsync("Temp", 5, "Nobody");
Console.WriteLine($"Temp course deleted: {await courses.DeleteAsync(temp.Id)}");

static async Task TryAsync(Func<Task> action)
{
    try { await action(); }
    catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
    {
        Console.WriteLine($"Rejected: {ex.Message}");
    }
}
