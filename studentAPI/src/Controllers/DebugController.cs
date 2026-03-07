using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/debug/seed")]
[AllowAnonymous]
public class DebugController : ControllerBase
{
    private readonly IDebugSeedService _debugSeedService;

    public DebugController(IDebugSeedService debugSeedService)
    {
        _debugSeedService = debugSeedService;
    }

    [HttpGet("status")]
    public async Task<IActionResult> Status()
    {
        var status = await _debugSeedService.GetStatusAsync();
        if (status is null)
        {
            return Forbid();
        }

        return Ok(status);
    }

    [HttpGet("run")]
    public async Task<IActionResult> Run()
    {
        bool executed = await _debugSeedService.RunSeedAsync();
        if (!executed)
        {
            return Forbid();
        }

        return Ok(new
        {
            message = "SeedData executed successfully.",
            link = "/api/debug/seed/status"
        });
    }
}
