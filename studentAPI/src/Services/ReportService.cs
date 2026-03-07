using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.Models.DTOs.Report;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _context;

    public ReportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TranscriptItemResponse>> GetStudentTranscriptAsync(string mssv)
    {
        return await _context.DiemMons
            .AsNoTracking()
            .Where(g => g.MSSV == mssv)
            .Join(_context.LopHocPhans.AsNoTracking(),
                g => g.MLHP,
                l => l.MLHP,
                (g, l) => new { g, l })
            .Join(_context.Subjects.AsNoTracking(),
                gl => gl.l.MaMonHoc,
                s => s.MaMonHoc,
                (gl, s) => new TranscriptItemResponse
                {
                    MSSV = gl.g.MSSV,
                    MLHP = gl.g.MLHP,
                    SubjectCode = s.MaMonHoc,
                    SubjectName = s.Name,
                    Credits = s.Credits,
                    DiemGK = gl.g.DiemGK,
                    DiemQT = gl.g.DiemQT,
                    DiemTK = gl.g.DiemTK,
                    KetQua = gl.g.KetQua ?? string.Empty
                })
            .ToListAsync();
    }
}
