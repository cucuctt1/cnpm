using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models.DTOs.Grade;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/grades")]
[Authorize]
public class GradesController : ControllerBase
{
    private readonly IGradeService _gradeService;

    public GradesController(IGradeService gradeService)
    {
        _gradeService = gradeService;
    }

    [HttpGet("student/{mssv}")]
    [Authorize(Roles = "ADMIN,LECTURER,STUDENT")]
    public async Task<IActionResult> GetByStudent(string mssv)
    {
        var grades = await _gradeService.GetByStudentAsync(mssv);
        return Ok(grades);
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN,LECTURER")]
    public async Task<IActionResult> Upsert([FromBody] UpsertGradeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.MSSV) || string.IsNullOrWhiteSpace(request.MLHP))
        {
            return BadRequest(new { message = "MSSV and MLHP are required." });
        }

        GradeResponse? grade = await _gradeService.UpsertAsync(request);
        if (grade is null)
        {
            return BadRequest(new { message = "Invalid student or class." });
        }

        return Ok(grade);
    }
}
