using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.Models.DTOs.Subject;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/subjects")]
[Authorize]
public class SubjectsController : ControllerBase
{
    private readonly AppDbContext _context;

    public SubjectsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize(Roles = "ADMIN,LECTURER,STUDENT")]
    public async Task<IActionResult> GetAll()
    {
        var subjects = await _context.Subjects
            .AsNoTracking()
            .OrderBy(s => s.MaMonHoc)
            .Select(s => new SubjectResponse
            {
                MaMonHoc = s.MaMonHoc,
                Name = s.Name,
                Credits = s.Credits,
                Description = s.Description,
                MaKhoa = s.MaKhoa
            })
            .ToListAsync();

        return Ok(subjects);
    }
}
