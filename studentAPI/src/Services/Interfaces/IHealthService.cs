namespace StudentAPI.Services.Interfaces;

public interface IHealthService
{
    Task<bool> CanConnectDatabaseAsync();
}
