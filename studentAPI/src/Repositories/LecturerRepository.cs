using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.Models.Entities;
using StudentAPI.Repositories.Interfaces;

namespace StudentAPI.Repositories;

public class LecturerRepository : ILecturerRepository
{
    private readonly AppDbContext _context;

    public LecturerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Lecturer>> GetAllAsync()
    {
        return await _context.Lecturers
            .AsNoTracking()
            .OrderBy(l => l.MaGiangVien)
            .ToListAsync();
    }

    public async Task<Lecturer?> GetByIdAsync(string maGiangVien)
    {
        return await _context.Lecturers
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.MaGiangVien == maGiangVien);
    }
}
