using StudentAPI.Models.DTOs.Report;

namespace StudentAPI.Services.Interfaces;

public interface IReportService
{
    Task<IReadOnlyList<TranscriptItemResponse>> GetStudentTranscriptAsync(string mssv);
}
