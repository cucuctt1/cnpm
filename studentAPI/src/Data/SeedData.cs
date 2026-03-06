using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentAPI.Models.Entities;

namespace StudentAPI.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();
        AppDbContext context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        IPasswordHasher<User> hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        Random rng = new();

        if (!await context.Khoas.AnyAsync())
        {
            List<Khoa> khoas =
            [
                new() { MaKhoa = "CNTT", Name = "Cong nghe thong tin", Description = "Khoa CNTT" },
                new() { MaKhoa = "QTKD", Name = "Quan tri kinh doanh", Description = "Khoa QTKD" },
                new() { MaKhoa = "DTVT", Name = "Dien tu vien thong", Description = "Khoa DTVT" }
            ];

            context.Khoas.AddRange(khoas);
            await context.SaveChangesAsync();
        }

        if (!await context.HocKys.AnyAsync())
        {
            List<HocKy> hocKys =
            [
                new()
                {
                    MaHK = "HK2025A",
                    Name = "Hoc ky 1",
                    AcademicYear = "2025-2026",
                    StartDate = new DateTime(2025, 9, 1),
                    EndDate = new DateTime(2026, 1, 15)
                },
                new()
                {
                    MaHK = "HK2025B",
                    Name = "Hoc ky 2",
                    AcademicYear = "2025-2026",
                    StartDate = new DateTime(2026, 2, 1),
                    EndDate = new DateTime(2026, 6, 15)
                }
            ];

            context.HocKys.AddRange(hocKys);
            await context.SaveChangesAsync();
        }

        List<Khoa> allKhoas = await context.Khoas.AsNoTracking().ToListAsync();
        List<HocKy> allHocKys = await context.HocKys.AsNoTracking().ToListAsync();

        if (!await context.Subjects.AnyAsync())
        {
            List<Subject> subjects =
            [
                new() { MaMonHoc = "MH001", Name = "Lap trinh C#", Credits = 3, Description = "Nhap mon C#", MaKhoa = "CNTT" },
                new() { MaMonHoc = "MH002", Name = "Co so du lieu", Credits = 3, Description = "MySQL + SQL", MaKhoa = "CNTT" },
                new() { MaMonHoc = "MH003", Name = "Cau truc du lieu", Credits = 4, Description = "DSA", MaKhoa = "CNTT" },
                new() { MaMonHoc = "MH004", Name = "Marketing can ban", Credits = 3, Description = "Marketing 101", MaKhoa = "QTKD" },
                new() { MaMonHoc = "MH005", Name = "Quan tri tai chinh", Credits = 3, Description = "Finance", MaKhoa = "QTKD" },
                new() { MaMonHoc = "MH006", Name = "Mach so", Credits = 3, Description = "Dien tu so", MaKhoa = "DTVT" }
            ];

            context.Subjects.AddRange(subjects);
            await context.SaveChangesAsync();
        }

        if (!await context.Lecturers.AnyAsync())
        {
            string[] names = ["Nguyen Van Nam", "Tran Thi Mai", "Le Quoc Bao", "Pham Thanh Son", "Doan Minh Chau"];
            string[] departments = ["Software", "Data", "Network", "Business", "Electronics"];

            List<Lecturer> lecturers = [];
            for (int i = 0; i < names.Length; i++)
            {
                string maGiangVien = $"GV{(i + 1):000}";
                Khoa khoa = allKhoas[rng.Next(allKhoas.Count)];

                lecturers.Add(new Lecturer
                {
                    MaGiangVien = maGiangVien,
                    FullName = names[i],
                    Email = $"{maGiangVien.ToLower()}@studentapi.local",
                    Phone = BuildPhone(rng),
                    Department = departments[i % departments.Length],
                    MaKhoa = khoa.MaKhoa
                });
            }

            context.Lecturers.AddRange(lecturers);
            await context.SaveChangesAsync();
        }

        if (!await context.Students.AnyAsync())
        {
            string[] firstNames = ["An", "Binh", "Chau", "Dung", "Giang", "Huy", "Khanh", "Linh", "Minh", "Nam", "Phuc", "Quang", "Thao", "Trang", "Vy"];
            string[] lastNames = ["Nguyen", "Tran", "Le", "Pham", "Hoang", "Do", "Bui"];
            string[] genders = ["Male", "Female"];

            List<Student> students = [];
            for (int i = 1; i <= 30; i++)
            {
                string mssv = $"SV{i:000}";
                string fullName = $"{lastNames[rng.Next(lastNames.Length)]} {firstNames[rng.Next(firstNames.Length)]}";
                Khoa khoa = allKhoas[rng.Next(allKhoas.Count)];

                students.Add(new Student
                {
                    MSSV = mssv,
                    FullName = fullName,
                    Email = $"{mssv.ToLower()}@studentapi.local",
                    DateOfBirth = new DateTime(rng.Next(2002, 2006), rng.Next(1, 13), rng.Next(1, 28)),
                    Gender = genders[rng.Next(genders.Length)],
                    Phone = BuildPhone(rng),
                    ClassName = $"CTK{rng.Next(43, 47)}",
                    MaKhoa = khoa.MaKhoa
                });
            }

            context.Students.AddRange(students);
            await context.SaveChangesAsync();
        }

        List<Lecturer> allLecturers = await context.Lecturers.AsNoTracking().ToListAsync();
        List<Subject> allSubjects = await context.Subjects.AsNoTracking().ToListAsync();

        if (!await context.LopHocPhans.AnyAsync())
        {
            List<LopHocPhan> classes = [];
            int index = 1;

            foreach (HocKy hocKy in allHocKys)
            {
                foreach (Subject subject in allSubjects)
                {
                    Lecturer lecturer = allLecturers[rng.Next(allLecturers.Count)];
                    DateTime startDate = hocKy.StartDate?.AddDays(rng.Next(0, 30)) ?? DateTime.UtcNow.Date;

                    classes.Add(new LopHocPhan
                    {
                        MLHP = $"LHP{index:000}",
                        ClassName = $"{subject.Name} - Nhom {rng.Next(1, 4)}",
                        TotalPeriods = rng.Next(30, 61),
                        StartDate = startDate,
                        Room = $"A{rng.Next(100, 600)}",
                        MaGiangVien = lecturer.MaGiangVien,
                        MaHK = hocKy.MaHK,
                        MaMonHoc = subject.MaMonHoc
                    });

                    index++;
                }
            }

            context.LopHocPhans.AddRange(classes);
            await context.SaveChangesAsync();
        }

        List<Student> allStudents = await context.Students.AsNoTracking().ToListAsync();
        List<LopHocPhan> allClasses = await context.LopHocPhans.AsNoTracking().ToListAsync();

        if (!await context.DangKys.AnyAsync())
        {
            List<DangKy> registrations = [];

            foreach (Student student in allStudents)
            {
                int classCount = rng.Next(2, 5);
                foreach (LopHocPhan lop in allClasses.OrderBy(_ => rng.Next()).Take(classCount))
                {
                    registrations.Add(new DangKy
                    {
                        MSSV = student.MSSV,
                        MLHP = lop.MLHP
                    });
                }
            }

            context.DangKys.AddRange(registrations);
            await context.SaveChangesAsync();
        }

        if (!await context.DiemMons.AnyAsync())
        {
            List<DangKy> allRegistrations = await context.DangKys.AsNoTracking().ToListAsync();
            List<DiemMon> grades = [];

            foreach (DangKy registration in allRegistrations)
            {
                decimal diemGK = Math.Round((decimal)(rng.NextDouble() * 6 + 3), 2);
                decimal diemQT = Math.Round((decimal)(rng.NextDouble() * 6 + 3), 2);
                decimal diemTK = Math.Round(diemGK * 0.3m + diemQT * 0.7m, 2);

                grades.Add(new DiemMon
                {
                    MSSV = registration.MSSV,
                    MLHP = registration.MLHP,
                    DiemGK = diemGK,
                    DiemQT = diemQT,
                    DiemTK = diemTK,
                    KetQua = diemTK >= 5m ? "PASS" : "FAIL"
                });
            }

            context.DiemMons.AddRange(grades);
            await context.SaveChangesAsync();
        }

        if (!await context.Users.AnyAsync(u => u.Role == "ADMIN"))
        {
            User admin = new()
            {
                Username = "admin",
                Role = "ADMIN",
                MustChangePassword = true
            };

            admin.PasswordHash = hasher.HashPassword(admin, "admin@123");
            context.Users.Add(admin);
            await context.SaveChangesAsync();
        }

        if (!await context.Users.AnyAsync(u => u.Role == "LECTURER"))
        {
            List<Lecturer> lecturers = await context.Lecturers.AsNoTracking().ToListAsync();
            foreach (Lecturer lecturer in lecturers)
            {
                User user = new()
                {
                    Username = $"lecturer_{lecturer.MaGiangVien.ToLower()}",
                    Role = "LECTURER",
                    MustChangePassword = true,
                    MaGiangVien = lecturer.MaGiangVien
                };

                user.PasswordHash = hasher.HashPassword(user, "123456");
                context.Users.Add(user);
            }

            await context.SaveChangesAsync();
        }

        if (!await context.Users.AnyAsync(u => u.Role == "STUDENT"))
        {
            List<Student> students = await context.Students.AsNoTracking().Take(20).ToListAsync();
            foreach (Student student in students)
            {
                User user = new()
                {
                    Username = $"student_{student.MSSV.ToLower()}",
                    Role = "STUDENT",
                    MustChangePassword = true,
                    MSSV = student.MSSV
                };

                user.PasswordHash = hasher.HashPassword(user, "123456");
                context.Users.Add(user);
            }

            await context.SaveChangesAsync();
        }
    }

    private static string BuildPhone(Random rng)
    {
        return $"09{rng.Next(10000000, 99999999)}";
    }
}
