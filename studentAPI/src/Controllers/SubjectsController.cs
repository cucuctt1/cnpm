using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models.DTOs.Subject;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/subjects")]
[Authorize]
public class SubjectsController : ControllerBase
{
    private readonly ISubjectService _subjectService;

    public SubjectsController(ISubjectService subjectService)
    {
        _subjectService = subjectService;
    }

    [HttpGet]
    [Authorize(Roles = "ADMIN,LECTURER,STUDENT")]
    public async Task<IActionResult> GetAll()
    {
        IReadOnlyList<SubjectResponse> subjects = await _subjectService.GetAllAsync();

        return Ok(subjects);
    }
}
