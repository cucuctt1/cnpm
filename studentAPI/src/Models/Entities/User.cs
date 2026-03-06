using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAPI.Models.Entities;

[Table("USERS")]
public class User
{
    [Key]
    [Column("USER_ID")]
    public int Id { get; set; }

    [Required]
    [Column("USERNAME")]
    public string Username { get; set; } = string.Empty;

    [Required]
    [Column("PASSWORD_HASH")]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [Column("ROLE")]
    public string Role { get; set; } = string.Empty;

    [Column("MUST_CHANGE_PASSWORD")]
    public bool MustChangePassword { get; set; } = true;

    [Column("MSSV")]
    public string? MSSV { get; set; }

    [ForeignKey("MSSV")]
    public Student? Student { get; set; }

    [Column("MA_GIANG_VIEN")]
    public string? MaGiangVien { get; set; }

    [ForeignKey("MaGiangVien")]
    public Lecturer? Lecturer { get; set; }
}