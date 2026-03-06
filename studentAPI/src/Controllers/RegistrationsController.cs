using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.Models.Entities;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/registrations")]
[Authorize]
public class RegistrationsController : ControllerBase
{
    private readonly AppDbContext _context;

    public RegistrationsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("student/{mssv}")]
    [Authorize(Roles = "ADMIN,LECTURER,STUDENT")]
    public async Task<IActionResult> GetByStudent(string mssv)
    {
        var registrations = await _context.DangKys
            .AsNoTracking()
            .Where(r => r.MSSV == mssv)
            .Select(r => new { r.MSSV, r.MLHP })
            .ToListAsync();

        return Ok(registrations);
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,STUDENT")]
    public async Task<IActionResult> Register([FromBody] DangKy request)
    {
        bool exists = await _context.DangKys.AnyAsync(d => d.MSSV == request.MSSV && d.MLHP == request.MLHP);
        if (exists)
        {
            return Conflict(new { message = "Already registered." });
        }

        bool hasStudent = await _context.Students.AnyAsync(s => s.MSSV == request.MSSV);
        bool hasClass = await _context.LopHocPhans.AnyAsync(l => l.MLHP == request.MLHP);

        if (!hasStudent || !hasClass)
        {
            return BadRequest(new { message = "Invalid student or class." });
        }

        _context.DangKys.Add(new DangKy { MSSV = request.MSSV, MLHP = request.MLHP });
        await _context.SaveChangesAsync();

        return Ok(new { message = "Registration created." });
    }

    [HttpDelete]
    [Authorize(Roles = "ADMIN,STUDENT")]
    public async Task<IActionResult> Unregister([FromQuery] string mssv, [FromQuery] string mlhp)
    {
        DangKy? row = await _context.DangKys.FirstOrDefaultAsync(d => d.MSSV == mssv && d.MLHP == mlhp);
        if (row is null)
        {
            return NotFound(new { message = "Registration not found." });
        }

        _context.DangKys.Remove(row);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
