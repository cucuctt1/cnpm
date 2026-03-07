using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.Models.DTOs.Debug;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Services;

public class DebugSeedService : IDebugSeedService
{
    private readonly AppDbContext _context;
    private readonly IServiceProvider _services;
    private readonly IWebHostEnvironment _environment;

    public DebugSeedService(AppDbContext context, IServiceProvider services, IWebHostEnvironment environment)
    {
        _context = context;
        _services = services;
        _environment = environment;
    }

    public async Task<DebugSeedStatusResponse?> GetStatusAsync()
    {
        if (!_environment.IsDevelopment())
        {
            return null;
        }

        DebugSeedCountsResponse counts = new()
        {
            Khoa = await _context.Khoas.CountAsync(),
            HocKy = await _context.HocKys.CountAsync(),
            MonHoc = await _context.Subjects.CountAsync(),
            GiangVien = await _context.Lecturers.CountAsync(),
            SinhVien = await _context.Students.CountAsync(),
            LopHocPhan = await _context.LopHocPhans.CountAsync(),
            DangKy = await _context.DangKys.CountAsync(),
            DiemMon = await _context.DiemMons.CountAsync(),
            Users = await _context.Users.CountAsync()
        };

        return new DebugSeedStatusResponse
        {
            Environment = _environment.EnvironmentName,
            Seeded = counts.Khoa > 0 && counts.HocKy > 0 && counts.MonHoc > 0 && counts.GiangVien > 0 && counts.SinhVien > 0,
            Counts = counts
        };
    }

    public async Task<bool> RunSeedAsync()
    {
        if (!_environment.IsDevelopment())
        {
            return false;
        }

        await SeedData.InitializeAsync(_services);
        return true;
    }
}
