using StudentAPI.Models.DTOs.Subject;

namespace StudentAPI.Services.Interfaces;

public interface ISubjectService
{
    Task<IReadOnlyList<SubjectResponse>> GetAllAsync();
}
