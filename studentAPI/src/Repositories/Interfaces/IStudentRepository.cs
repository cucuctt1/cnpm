using StudentAPI.Models.Entities;

namespace StudentAPI.Repositories.Interfaces;

public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(string mssv);
    Task<bool> ExistsAsync(string mssv);
    Task AddAsync(Student student);
    void Remove(Student student);
}
