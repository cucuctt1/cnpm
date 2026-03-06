using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAPI.Models.Entities;

[Table("GIANG_VIEN")]
public class Lecturer
{
    [Key]
    [Column("MA_GIANG_VIEN")]
    public string MaGiangVien { get; set; } = string.Empty;

    [Column("HO_VA_TEN")]
    public string FullName { get; set; } = string.Empty;

    [Column("EMAIL")]
    public string? Email { get; set; }

    [Column("SDT")]
    public string? Phone { get; set; }

    [Column("BO_MON")]
    public string? Department { get; set; }

    [Column("MA_KHOA")]
    public string? MaKhoa { get; set; }

    public Khoa? Khoa { get; set; }

    public ICollection<LopHocPhan>? Classes { get; set; }

    public User? User { get; set; }
}