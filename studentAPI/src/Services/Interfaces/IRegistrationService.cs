using StudentAPI.Models.DTOs.Registration;

namespace StudentAPI.Services.Interfaces;

public interface IRegistrationService
{
    Task<IReadOnlyList<RegistrationResponse>> GetByStudentAsync(string mssv);
    Task<RegistrationCreateStatus> RegisterAsync(CreateRegistrationRequest request);
    Task<bool> UnregisterAsync(string mssv, string mlhp);
}

public enum RegistrationCreateStatus
{
    Created,
    AlreadyExists,
    InvalidReference
}
