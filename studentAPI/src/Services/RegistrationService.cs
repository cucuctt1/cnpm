using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.Models.DTOs.Registration;
using StudentAPI.Models.Entities;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Services;

public class RegistrationService : IRegistrationService
{
    private readonly AppDbContext _context;

    public RegistrationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<RegistrationResponse>> GetByStudentAsync(string mssv)
    {
        List<DangKy> registrations = await _context.DangKys
            .AsNoTracking()
            .Where(r => r.MSSV == mssv)
            .OrderBy(r => r.MLHP)
            .ToListAsync();

        return registrations.Select(r => new RegistrationResponse
        {
            MSSV = r.MSSV,
            MLHP = r.MLHP
        }).ToList();
    }

    public async Task<RegistrationCreateStatus> RegisterAsync(CreateRegistrationRequest request)
    {
        bool exists = await _context.DangKys.AnyAsync(d => d.MSSV == request.MSSV && d.MLHP == request.MLHP);
        if (exists)
        {
            return RegistrationCreateStatus.AlreadyExists;
        }

        bool hasStudent = await _context.Students.AnyAsync(s => s.MSSV == request.MSSV);
        bool hasClass = await _context.LopHocPhans.AnyAsync(l => l.MLHP == request.MLHP);
        if (!hasStudent || !hasClass)
        {
            return RegistrationCreateStatus.InvalidReference;
        }

        _context.DangKys.Add(new DangKy
        {
            MSSV = request.MSSV,
            MLHP = request.MLHP
        });

        await _context.SaveChangesAsync();
        return RegistrationCreateStatus.Created;
    }

    public async Task<bool> UnregisterAsync(string mssv, string mlhp)
    {
        DangKy? row = await _context.DangKys.FirstOrDefaultAsync(d => d.MSSV == mssv && d.MLHP == mlhp);
        if (row is null)
        {
            return false;
        }

        _context.DangKys.Remove(row);
        await _context.SaveChangesAsync();

        return true;
    }
}
