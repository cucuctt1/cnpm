using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAPI.Models.Entities;

[Table("SINH_VIEN")]
public class Student
{
    [Key]
    [Column("MSSV")]
    public string MSSV { get; set; } = string.Empty;

    [Column("HO_VA_TEN")]
    public string FullName { get; set; } = string.Empty;

    [Column("EMAIL")]
    public string? Email { get; set; }

    [Column("NGAY_SINH")]
    public DateTime? DateOfBirth { get; set; }

    [Column("GIOI_TINH")]
    public string? Gender { get; set; }

    [Column("SDT")]
    public string? Phone { get; set; }

    [Column("LOP")]
    public string? ClassName { get; set; }

    [Column("MA_KHOA")]
    public string? MaKhoa { get; set; }

    public Khoa? Khoa { get; set; }

    public ICollection<DangKy>? Registrations { get; set; }
    public ICollection<DiemMon>? Grades { get; set; }

    public User? User { get; set; }
}