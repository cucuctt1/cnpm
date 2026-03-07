using StudentAPI.Data;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Services;

public class HealthService : IHealthService
{
    private readonly AppDbContext _context;

    public HealthService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CanConnectDatabaseAsync()
    {
        return await _context.Database.CanConnectAsync();
    }
}
