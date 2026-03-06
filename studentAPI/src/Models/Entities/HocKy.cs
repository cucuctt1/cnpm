using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAPI.Models.Entities;

[Table("HOC_KY")]
public class HocKy
{
    [Key]
    [Column("MA_HK")]
    public string MaHK { get; set; } = string.Empty;

    [Column("TEN_HK")]
    public string Name { get; set; } = string.Empty;

    [Column("NAM_HOC")]
    public string? AcademicYear { get; set; }

    [Column("NGAY_BD")]
    public DateTime? StartDate { get; set; }

    [Column("NGAY_KT")]
    public DateTime? EndDate { get; set; }

    public ICollection<LopHocPhan>? Classes { get; set; }
}
