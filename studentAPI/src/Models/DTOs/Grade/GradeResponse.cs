namespace StudentAPI.Models.DTOs.Grade;

public class GradeResponse
{
    public string MSSV { get; set; } = string.Empty;
    public string MLHP { get; set; } = string.Empty;
    public decimal? DiemGK { get; set; }
    public decimal? DiemQT { get; set; }
    public decimal? DiemTK { get; set; }
    public string? KetQua { get; set; }
}
