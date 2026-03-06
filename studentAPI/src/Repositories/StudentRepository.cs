using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.Models.Entities;
using StudentAPI.Repositories.Interfaces;

namespace StudentAPI.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Student>> GetAllAsync()
    {
        return await _context.Students
            .AsNoTracking()
            .OrderBy(s => s.MSSV)
            .ToListAsync();
    }

    public async Task<Student?> GetByIdAsync(string mssv)
    {
        return await _context.Students.FirstOrDefaultAsync(s => s.MSSV == mssv);
    }

    public async Task<bool> ExistsAsync(string mssv)
    {
        return await _context.Students.AnyAsync(s => s.MSSV == mssv);
    }

    public async Task AddAsync(Student student)
    {
        await _context.Students.AddAsync(student);
    }

    public void Remove(Student student)
    {
        _context.Students.Remove(student);
    }
}
