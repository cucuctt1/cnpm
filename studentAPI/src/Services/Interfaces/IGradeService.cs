using StudentAPI.Models.DTOs.Grade;

namespace StudentAPI.Services.Interfaces;

public interface IGradeService
{
    Task<IReadOnlyList<GradeResponse>> GetByStudentAsync(string mssv);
    Task<GradeResponse?> UpsertAsync(UpsertGradeRequest request);
}
