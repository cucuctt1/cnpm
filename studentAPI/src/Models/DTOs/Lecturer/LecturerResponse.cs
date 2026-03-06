namespace StudentAPI.Models.DTOs.Lecturer;

public class LecturerResponse
{
    public string MaGiangVien { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Department { get; set; }
    public string? MaKhoa { get; set; }
}
