using StudentAPI.Models.DTOs.Student;

namespace StudentAPI.Services.Interfaces;

public interface IStudentService
{
    Task<IReadOnlyList<StudentResponse>> GetAllAsync();
    Task<StudentResponse?> GetByIdAsync(string mssv);
    Task<StudentResponse?> CreateAsync(CreateStudentRequest request);
    Task<StudentResponse?> UpdateAsync(string mssv, UpdateStudentRequest request);
    Task<bool> DeleteAsync(string mssv);
}
