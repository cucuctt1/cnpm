using Microsoft.AspNetCore.Mvc;
using dotenv.net;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{

    private readonly IHealthService _healthService;
    private readonly ILogger<HealthController> _logger;

    public HealthController(IHealthService healthService, ILogger<HealthController> logger)
    {
        _healthService = healthService;
        _logger = logger;
    }

    [HttpGet("db")]
    public async Task<IActionResult> CheckDatabase()
    {
        // for debug only
        DotEnv.Load();
        try
        {
            bool canConnect = await _healthService.CanConnectDatabaseAsync();

            if (canConnect)
            {
                _logger.LogInformation("Database connection successful at {time}", DateTime.UtcNow);

                return Ok(new
                {
                    status = "Database connected"
                });
            }

            _logger.LogWarning($"host={Environment.GetEnvironmentVariable("database_URL")}, port={Environment.GetEnvironmentVariable("database_port")}, password={Environment.GetEnvironmentVariable("database_password")}, user={Environment.GetEnvironmentVariable("database_user")}, name={Environment.GetEnvironmentVariable("database_name")}", DateTime.UtcNow);

            return StatusCode(500, new
            {
                status = "Database not reachable"
            });
        }
        catch (Exception ex)
        {
            // Detailed internal log
            _logger.LogError(ex, "Database connection error at {time}", DateTime.UtcNow);

            // Secure response
            return StatusCode(500, new
            {
                status = "Database error"
            });
        }
    }
}