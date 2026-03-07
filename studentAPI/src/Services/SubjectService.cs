using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.Models.DTOs.Subject;
using StudentAPI.Models.Entities;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Services;

public class SubjectService : ISubjectService
{
    private readonly AppDbContext _context;

    public SubjectService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<SubjectResponse>> GetAllAsync()
    {
        List<Subject> subjects = await _context.Subjects
            .AsNoTracking()
            .OrderBy(s => s.MaMonHoc)
            .ToListAsync();

        return subjects.Select(s => new SubjectResponse
        {
            MaMonHoc = s.MaMonHoc,
            Name = s.Name,
            Credits = s.Credits,
            Description = s.Description,
            MaKhoa = s.MaKhoa
        }).ToList();
    }
}
