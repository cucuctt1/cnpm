using StudentAPI.Models.DTOs.Debug;

namespace StudentAPI.Services.Interfaces;

public interface IDebugSeedService
{
    Task<DebugSeedStatusResponse?> GetStatusAsync();
    Task<bool> RunSeedAsync();
}
