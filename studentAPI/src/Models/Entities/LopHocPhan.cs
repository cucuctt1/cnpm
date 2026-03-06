using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAPI.Models.Entities;

[Table("LOP_HOC_PHAN")]
public class LopHocPhan
{
    [Key]
    [Column("MLHP")]
    public string MLHP { get; set; } = string.Empty;

    [Column("TEN_LOP")]
    public string? ClassName { get; set; }

    [Column("SO_TIET")]
    public int? TotalPeriods { get; set; }

    [Column("NGAY_BD")]
    public DateTime? StartDate { get; set; }

    [Column("PHONG_HOC")]
    public string? Room { get; set; }

    [Column("MA_GIANG_VIEN")]
    public string? MaGiangVien { get; set; }

    [Column("MA_HK")]
    public string? MaHK { get; set; }

    [Column("MA_MON_HOC")]
    public string? MaMonHoc { get; set; }

    public Lecturer? Lecturer { get; set; }
    public HocKy? HocKy { get; set; }
    public Subject? Subject { get; set; }

    public ICollection<DangKy>? Registrations { get; set; }
    public ICollection<DiemMon>? Grades { get; set; }
}