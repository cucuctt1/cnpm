using StudentAPI.Data;
using StudentAPI.Repositories.Interfaces;

namespace StudentAPI.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context, IStudentRepository students, ILecturerRepository lecturers)
    {
        _context = context;
        Students = students;
        Lecturers = lecturers;
    }

    public IStudentRepository Students { get; }
    public ILecturerRepository Lecturers { get; }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}
