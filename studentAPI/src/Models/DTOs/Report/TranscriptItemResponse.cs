namespace StudentAPI.Models.DTOs.Report;

public class TranscriptItemResponse
{
    public string MSSV { get; set; } = string.Empty;
    public string MLHP { get; set; } = string.Empty;
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int Credits { get; set; }
    public decimal? DiemGK { get; set; }
    public decimal? DiemQT { get; set; }
    public decimal? DiemTK { get; set; }
    public string KetQua { get; set; } = string.Empty;
}
