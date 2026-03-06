using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.Models.DTOs.Student;
using StudentAPI.Models.Entities;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Services;

public class StudentService : IStudentService
{
    private readonly AppDbContext _context;

    public StudentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<StudentResponse>> GetAllAsync()
    {
        List<Student> students = await _context.Students
            .AsNoTracking()
            .OrderBy(s => s.MSSV)
            .ToListAsync();

        return students.Select(MapToResponse).ToList();
    }

    public async Task<StudentResponse?> GetByIdAsync(string mssv)
    {
        Student? student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.MSSV == mssv);

        return student is null ? null : MapToResponse(student);
    }

    public async Task<StudentResponse?> CreateAsync(CreateStudentRequest request)
    {
        bool exists = await _context.Students.AnyAsync(s => s.MSSV == request.MSSV);
        if (exists)
        {
            return null;
        }

        Student student = new()
        {
            MSSV = request.MSSV,
            FullName = request.FullName,
            Email = request.Email,
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            Phone = request.Phone,
            ClassName = request.ClassName,
            MaKhoa = request.MaKhoa
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return MapToResponse(student);
    }

    public async Task<StudentResponse?> UpdateAsync(string mssv, UpdateStudentRequest request)
    {
        Student? student = await _context.Students.FirstOrDefaultAsync(s => s.MSSV == mssv);
        if (student is null)
        {
            return null;
        }

        student.FullName = request.FullName;
        student.Email = request.Email;
        student.DateOfBirth = request.DateOfBirth;
        student.Gender = request.Gender;
        student.Phone = request.Phone;
        student.ClassName = request.ClassName;
        student.MaKhoa = request.MaKhoa;

        await _context.SaveChangesAsync();
        return MapToResponse(student);
    }

    public async Task<bool> DeleteAsync(string mssv)
    {
        Student? student = await _context.Students.FirstOrDefaultAsync(s => s.MSSV == mssv);
        if (student is null)
        {
            return false;
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return true;
    }

    private static StudentResponse MapToResponse(Student student)
    {
        return new StudentResponse
        {
            MSSV = student.MSSV,
            FullName = student.FullName,
            Email = student.Email,
            DateOfBirth = student.DateOfBirth,
            Gender = student.Gender,
            Phone = student.Phone,
            ClassName = student.ClassName,
            MaKhoa = student.MaKhoa
        };
    }
}
