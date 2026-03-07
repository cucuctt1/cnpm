using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models.DTOs.Report;
using StudentAPI.Services.Interfaces;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("students/{mssv}/transcript")]
    [Authorize(Roles = "ADMIN,LECTURER,STUDENT")]
    public async Task<IActionResult> StudentTranscript(string mssv)
    {
        IReadOnlyList<TranscriptItemResponse> transcript = await _reportService.GetStudentTranscriptAsync(mssv);

        return Ok(transcript);
    }
}
