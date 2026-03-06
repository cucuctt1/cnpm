using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAPI.Models.Entities;

[Table("DANG_KY")]
public class DangKy
{
    public string MSSV { get; set; } = string.Empty;
    public string MLHP { get; set; } = string.Empty;

    public Student? Student { get; set; }
    public LopHocPhan? LopHocPhan { get; set; }
}
