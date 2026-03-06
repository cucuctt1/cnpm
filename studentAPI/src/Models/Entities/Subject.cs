using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAPI.Models.Entities;

[Table("MON_HOC")]
public class Subject
{
    [Key]
    [Column("MA_MON_HOC")]
    public string MaMonHoc { get; set; } = string.Empty;

    [Column("TEN_MON_HOC")]
    public string Name { get; set; } = string.Empty;

    [Column("SO_TIN_CHI")]
    public int Credits { get; set; }

    [Column("MO_TA")]
    public string? Description { get; set; }

    [Column("MA_KHOA")]
    public string? MaKhoa { get; set; }

    public Khoa? Khoa { get; set; }

    public ICollection<LopHocPhan>? Classes { get; set; }
}