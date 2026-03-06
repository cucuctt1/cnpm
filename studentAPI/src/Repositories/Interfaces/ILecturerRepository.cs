using StudentAPI.Models.Entities;

namespace StudentAPI.Repositories.Interfaces;

public interface ILecturerRepository
{
    Task<IReadOnlyList<Lecturer>> GetAllAsync();
    Task<Lecturer?> GetByIdAsync(string maGiangVien);
}
