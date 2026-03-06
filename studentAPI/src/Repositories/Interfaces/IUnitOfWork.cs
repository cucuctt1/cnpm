namespace StudentAPI.Repositories.Interfaces;

public interface IUnitOfWork
{
    IStudentRepository Students { get; }
    ILecturerRepository Lecturers { get; }
    Task<int> SaveChangesAsync();
}
