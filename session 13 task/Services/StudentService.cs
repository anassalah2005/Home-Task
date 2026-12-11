using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Services;

public class StudentService(SchoolContext db)
{
    public async Task<Student> CreateAsync(string name, string email, DateOnly dateOfBirth)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        var student = new Student { Name = name, Email = email, DateOfBirth = dateOfBirth };
        db.Students.Add(student);
        await db.SaveChangesAsync();
        return student;
    }

    public async Task<Student?> GetByIdAsync(int id)
        => await db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);

    public async Task<List<Student>> GetAllAsync()
        => await db.Students.AsNoTracking().ToListAsync();

    public async Task<bool> UpdateAsync(int id, string name, string email, DateOnly dateOfBirth)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        var student = await db.Students.FindAsync(id);   // retrieve
        if (student is null) return false;

        student.Name = name;                             // modify
        student.Email = email;
        student.DateOfBirth = dateOfBirth;
        await db.SaveChangesAsync();                     // save
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await db.Students.FindAsync(id);
        if (student is null) return false;

        db.Students.Remove(student);
        await db.SaveChangesAsync();
        return true;
    }
}
