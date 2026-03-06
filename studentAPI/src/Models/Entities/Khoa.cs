using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAPI.Models.Entities;

[Table("KHOA")]
public class Khoa
{
    [Key]
    [Column("MA_KHOA")]
    public string MaKhoa { get; set; } = string.Empty;

    [Column("TEN_KHOA")]
    public string Name { get; set; } = string.Empty;

    [Column("MO_TA")]
    public string? Description { get; set; }

    public ICollection<Student>? Students { get; set; }
    public ICollection<Lecturer>? Lecturers { get; set; }
    public ICollection<Subject>? Subjects { get; set; }
}