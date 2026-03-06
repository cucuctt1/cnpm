namespace StudentAPI.Models.DTOs.Student;

public class CreateStudentRequest
{
    public string MSSV { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Phone { get; set; }
    public string? ClassName { get; set; }
    public string? MaKhoa { get; set; }
}
