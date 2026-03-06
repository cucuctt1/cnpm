using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("students/{mssv}/transcript")]
    [Authorize(Roles = "ADMIN,LECTURER,STUDENT")]
    public async Task<IActionResult> StudentTranscript(string mssv)
    {
        var transcript = await _context.DiemMons
            .AsNoTracking()
            .Where(g => g.MSSV == mssv)
            .Join(_context.LopHocPhans.AsNoTracking(),
                g => g.MLHP,
                l => l.MLHP,
                (g, l) => new { g, l })
            .Join(_context.Subjects.AsNoTracking(),
                gl => gl.l.MaMonHoc,
                s => s.MaMonHoc,
                (gl, s) => new
                {
                    gl.g.MSSV,
                    gl.g.MLHP,
                    SubjectCode = s.MaMonHoc,
                    SubjectName = s.Name,
                    Credits = s.Credits,
                    gl.g.DiemGK,
                    gl.g.DiemQT,
                    gl.g.DiemTK,
                    gl.g.KetQua
                })
            .ToListAsync();

        return Ok(transcript);
    }
}
