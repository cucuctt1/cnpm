using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models.DTOs.Student;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/students")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    [Authorize(Roles = "ADMIN,LECTURER")]
    public async Task<IActionResult> GetAll()
    {
        IReadOnlyList<StudentResponse> students = await _studentService.GetAllAsync();
        return Ok(students);
    }

    [HttpGet("{mssv}")]
    [Authorize(Roles = "ADMIN,LECTURER,STUDENT")]
    public async Task<IActionResult> GetById(string mssv)
    {
        StudentResponse? student = await _studentService.GetByIdAsync(mssv);
        if (student is null)
        {
            return NotFound(new { message = "Student not found." });
        }

        return Ok(student);
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Create([FromBody] CreateStudentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.MSSV) || string.IsNullOrWhiteSpace(request.FullName))
        {
            return BadRequest(new { message = "MSSV and full name are required." });
        }

        StudentResponse? created = await _studentService.CreateAsync(request);
        if (created is null)
        {
            return Conflict(new { message = "Student already exists." });
        }

        return CreatedAtAction(nameof(GetById), new { mssv = created.MSSV }, created);
    }

    [HttpPut("{mssv}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Update(string mssv, [FromBody] UpdateStudentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            return BadRequest(new { message = "Full name is required." });
        }

        StudentResponse? updated = await _studentService.UpdateAsync(mssv, request);
        if (updated is null)
        {
            return NotFound(new { message = "Student not found." });
        }

        return Ok(updated);
    }

    [HttpDelete("{mssv}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Delete(string mssv)
    {
        bool deleted = await _studentService.DeleteAsync(mssv);
        if (!deleted)
        {
            return NotFound(new { message = "Student not found." });
        }

        return NoContent();
    }
}
