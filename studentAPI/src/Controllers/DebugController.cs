using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/debug/seed")]
[AllowAnonymous]
public class DebugController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IServiceProvider _services;
    private readonly IWebHostEnvironment _environment;

    public DebugController(AppDbContext context, IServiceProvider services, IWebHostEnvironment environment)
    {
        _context = context;
        _services = services;
        _environment = environment;
    }

    [HttpGet("status")]
    public async Task<IActionResult> Status()
    {
        if (!_environment.IsDevelopment())
        {
            return Forbid();
        }

        var counts = new
        {
            khoa = await _context.Khoas.CountAsync(),
            hocKy = await _context.HocKys.CountAsync(),
            monHoc = await _context.Subjects.CountAsync(),
            giangVien = await _context.Lecturers.CountAsync(),
            sinhVien = await _context.Students.CountAsync(),
            lopHocPhan = await _context.LopHocPhans.CountAsync(),
            dangKy = await _context.DangKys.CountAsync(),
            diemMon = await _context.DiemMons.CountAsync(),
            users = await _context.Users.CountAsync()
        };

        return Ok(new
        {
            environment = _environment.EnvironmentName,
            seeded = counts.khoa > 0 && counts.hocKy > 0 && counts.monHoc > 0 && counts.giangVien > 0 && counts.sinhVien > 0,
            counts
        });
    }

    [HttpGet("run")]
    public async Task<IActionResult> Run()
    {
        if (!_environment.IsDevelopment())
        {
            return Forbid();
        }

        await SeedData.InitializeAsync(_services);

        return Ok(new
        {
            message = "SeedData executed successfully.",
            link = "/api/debug/seed/status"
        });
    }
}
