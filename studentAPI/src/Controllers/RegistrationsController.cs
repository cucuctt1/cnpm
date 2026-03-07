using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models.DTOs.Registration;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/registrations")]
[Authorize]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpGet("student/{mssv}")]
    [Authorize(Roles = "ADMIN,LECTURER,STUDENT")]
    public async Task<IActionResult> GetByStudent(string mssv)
    {
        IReadOnlyList<RegistrationResponse> registrations = await _registrationService.GetByStudentAsync(mssv);

        return Ok(registrations);
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,STUDENT")]
    public async Task<IActionResult> Register([FromBody] CreateRegistrationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.MSSV) || string.IsNullOrWhiteSpace(request.MLHP))
        {
            return BadRequest(new { message = "MSSV and MLHP are required." });
        }

        RegistrationCreateStatus status = await _registrationService.RegisterAsync(request);

        if (status == RegistrationCreateStatus.AlreadyExists)
        {
            return Conflict(new { message = "Already registered." });
        }

        if (status == RegistrationCreateStatus.InvalidReference)
        {
            return BadRequest(new { message = "Invalid student or class." });
        }

        return Ok(new { message = "Registration created." });
    }

    [HttpDelete]
    [Authorize(Roles = "ADMIN,STUDENT")]
    public async Task<IActionResult> Unregister([FromQuery] string mssv, [FromQuery] string mlhp)
    {
        bool deleted = await _registrationService.UnregisterAsync(mssv, mlhp);
        if (!deleted)
        {
            return NotFound(new { message = "Registration not found." });
        }

        return NoContent();
    }
}
