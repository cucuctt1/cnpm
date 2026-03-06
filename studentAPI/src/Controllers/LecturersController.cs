using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models.DTOs.Lecturer;
using StudentAPI.Repositories.Interfaces;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/lecturers")]
[Authorize]
public class LecturersController : ControllerBase
{
    private readonly ILecturerRepository _lecturerRepository;

    public LecturersController(ILecturerRepository lecturerRepository)
    {
        _lecturerRepository = lecturerRepository;
    }

    [HttpGet]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> GetAll()
    {
        var lecturers = await _lecturerRepository.GetAllAsync();

        return Ok(lecturers.Select(l => new LecturerResponse
        {
            MaGiangVien = l.MaGiangVien,
            FullName = l.FullName,
            Email = l.Email,
            Phone = l.Phone,
            Department = l.Department,
            MaKhoa = l.MaKhoa
        }));
    }

    [HttpGet("{maGiangVien}")]
    [Authorize(Roles = "ADMIN,LECTURER")]
    public async Task<IActionResult> GetById(string maGiangVien)
    {
        var lecturer = await _lecturerRepository.GetByIdAsync(maGiangVien);
        if (lecturer is null)
        {
            return NotFound(new { message = "Lecturer not found." });
        }

        return Ok(new LecturerResponse
        {
            MaGiangVien = lecturer.MaGiangVien,
            FullName = lecturer.FullName,
            Email = lecturer.Email,
            Phone = lecturer.Phone,
            Department = lecturer.Department,
            MaKhoa = lecturer.MaKhoa
        });
    }
}
