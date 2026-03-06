namespace StudentAPI.Models.DTOs.Subject;

public class SubjectResponse
{
    public string MaMonHoc { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Credits { get; set; }
    public string? Description { get; set; }
    public string? MaKhoa { get; set; }
}
