using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAPI.Models.Entities;

[Table("DIEM_MON")]
public class DiemMon
{
    [Column("MSSV")]
    public string MSSV { get; set; } = string.Empty;

    [Column("MLHP")]
    public string MLHP { get; set; } = string.Empty;

    [Column("DIEM_GK")]
    public decimal? DiemGK { get; set; }

    [Column("DIEM_QT")]
    public decimal? DiemQT { get; set; }

    [Column("DIEM_TK")]
    public decimal? DiemTK { get; set; }

    [Column("KET_QUA")]
    public string? KetQua { get; set; }

    public Student? Student { get; set; }
    public LopHocPhan? LopHocPhan { get; set; }
}