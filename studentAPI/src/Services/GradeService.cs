using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.Models.DTOs.Grade;
using StudentAPI.Models.Entities;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Services;

public class GradeService : IGradeService
{
    private readonly AppDbContext _context;

    public GradeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<GradeResponse>> GetByStudentAsync(string mssv)
    {
        List<DiemMon> grades = await _context.DiemMons
            .AsNoTracking()
            .Where(g => g.MSSV == mssv)
            .OrderBy(g => g.MLHP)
            .ToListAsync();

        return grades.Select(MapToResponse).ToList();
    }

    public async Task<GradeResponse?> UpsertAsync(UpsertGradeRequest request)
    {
        bool hasStudent = await _context.Students.AnyAsync(s => s.MSSV == request.MSSV);
        bool hasClass = await _context.LopHocPhans.AnyAsync(l => l.MLHP == request.MLHP);

        if (!hasStudent || !hasClass)
        {
            return null;
        }

        DiemMon? grade = await _context.DiemMons
            .FirstOrDefaultAsync(g => g.MSSV == request.MSSV && g.MLHP == request.MLHP);

        if (grade is null)
        {
            grade = new DiemMon
            {
                MSSV = request.MSSV,
                MLHP = request.MLHP
            };

            _context.DiemMons.Add(grade);
        }

        grade.DiemGK = request.DiemGK;
        grade.DiemQT = request.DiemQT;
        grade.DiemTK = request.DiemTK;
        grade.KetQua = BuildResult(request.DiemTK);

        await _context.SaveChangesAsync();
        return MapToResponse(grade);
    }

    private static string BuildResult(decimal? finalGrade)
    {
        if (!finalGrade.HasValue)
        {
            return "PENDING";
        }

        return finalGrade.Value >= 5m ? "PASS" : "FAIL";
    }

    private static GradeResponse MapToResponse(DiemMon grade)
    {
        return new GradeResponse
        {
            MSSV = grade.MSSV,
            MLHP = grade.MLHP,
            DiemGK = grade.DiemGK,
            DiemQT = grade.DiemQT,
            DiemTK = grade.DiemTK,
            KetQua = grade.KetQua
        };
    }
}
