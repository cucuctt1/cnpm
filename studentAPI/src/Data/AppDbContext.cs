using Microsoft.EntityFrameworkCore;
using StudentAPI.Models.Entities;

namespace StudentAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DangKy>()
            .HasKey(d => new { d.MSSV, d.MLHP });

        modelBuilder.Entity<DiemMon>()
            .HasKey(d => new { d.MSSV, d.MLHP });

        modelBuilder.Entity<DangKy>()
            .HasOne(d => d.Student)
            .WithMany(s => s.Registrations)
            .HasForeignKey(d => d.MSSV);

        modelBuilder.Entity<DangKy>()
            .HasOne(d => d.LopHocPhan)
            .WithMany(l => l.Registrations)
            .HasForeignKey(d => d.MLHP);

        modelBuilder.Entity<DiemMon>()
            .HasOne(d => d.Student)
            .WithMany(s => s.Grades)
            .HasForeignKey(d => d.MSSV);

        modelBuilder.Entity<DiemMon>()
            .HasOne(d => d.LopHocPhan)
            .WithMany(l => l.Grades)
            .HasForeignKey(d => d.MLHP);

        modelBuilder.Entity<Student>()
            .HasOne(s => s.Khoa)
            .WithMany(k => k.Students)
            .HasForeignKey(s => s.MaKhoa)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Lecturer>()
            .HasOne(l => l.Khoa)
            .WithMany(k => k.Lecturers)
            .HasForeignKey(l => l.MaKhoa)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Subject>()
            .HasOne(s => s.Khoa)
            .WithMany(k => k.Subjects)
            .HasForeignKey(s => s.MaKhoa)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<LopHocPhan>()
            .HasOne(l => l.Lecturer)
            .WithMany(g => g.Classes)
            .HasForeignKey(l => l.MaGiangVien)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<LopHocPhan>()
            .HasOne(l => l.HocKy)
            .WithMany(h => h.Classes)
            .HasForeignKey(l => l.MaHK)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LopHocPhan>()
            .HasOne(l => l.Subject)
            .WithMany(s => s.Classes)
            .HasForeignKey(l => l.MaMonHoc)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Student>()
            .HasOne(s => s.User)
            .WithOne(u => u.Student)
            .HasForeignKey<User>(u => u.MSSV)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Lecturer>()
            .HasOne(l => l.User)
            .WithOne(u => u.Lecturer)
            .HasForeignKey<User>(u => u.MaGiangVien)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public DbSet<Student> Students { get; set; }
    public DbSet<Lecturer> Lecturers { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<LopHocPhan> LopHocPhans { get; set; }
    public DbSet<DangKy> DangKys { get; set; }
    public DbSet<DiemMon> DiemMons { get; set; }
    public DbSet<HocKy> HocKys { get; set; }
    public DbSet<Khoa> Khoas { get; set; }
    public DbSet<User> Users { get; set; }
}
