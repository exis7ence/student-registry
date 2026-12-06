using Microsoft.EntityFrameworkCore;
using StudentRegistry.Domain.Model;

namespace StudentRegistry.Infrastructure.Data;

public sealed class CatalogContext(DbContextOptions<CatalogContext> options) : DbContext(options)
{
    public DbSet<StudyGroup> Groups => Set<StudyGroup>();
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var groups = modelBuilder.Entity<StudyGroup>();
        groups.ToTable("Groups");
        groups.HasKey(item => item.Id);
        groups.HasIndex(item => item.Code).IsUnique();
        groups.Property(item => item.Code).HasMaxLength(24).IsRequired();
        groups.Property(item => item.ProgramName).HasMaxLength(120).IsRequired();
        groups.HasData(
            new
            {
                Id = new Guid("11111111-1111-4111-8111-111111111101"),
                Code = "IS-24",
                ProgramName = "Информационные системы и технологии",
                AdmissionYear = 2024
            },
            new
            {
                Id = new Guid("11111111-1111-4111-8111-111111111102"),
                Code = "PI-23",
                ProgramName = "Прикладная информатика",
                AdmissionYear = 2023
            },
            new
            {
                Id = new Guid("11111111-1111-4111-8111-111111111103"),
                Code = "IT-25",
                ProgramName = "Информатика и вычислительная техника",
                AdmissionYear = 2025
            });

        var students = modelBuilder.Entity<Student>();
        students.ToTable("Students");
        students.HasKey(item => item.Id);
        students.HasIndex(item => item.RecordNumber).IsUnique();
        students.Property(item => item.RecordNumber).HasMaxLength(24).IsRequired();
        students.Property(item => item.FullName).HasMaxLength(150).IsRequired();
        students.Property(item => item.Email).HasMaxLength(120).IsRequired();
        students.Property(item => item.Phone).HasMaxLength(30).IsRequired();
        students.Property(item => item.PreviousSchool).HasMaxLength(160).IsRequired();
        students.Property(item => item.Qualification).HasMaxLength(120).IsRequired();
        students.HasOne(item => item.StudyGroup).WithMany(item => item.Students)
            .HasForeignKey(item => item.StudyGroupId).OnDelete(DeleteBehavior.Restrict);
        students.HasData(
            new
            {
                Id = new Guid("11111111-1111-4111-8111-111111111201"),
                RecordNumber = "ST-2401",
                FullName = "Орлова Анна Павловна",
                Email = "anna.orlova@example.test",
                Phone = "+7 900 000-01-01",
                PreviousSchool = "Школа № 12",
                Qualification = "Аттестат о среднем общем образовании",
                GraduationYear = 2024,
                Status = StudentStatus.Active,
                StudyGroupId = new Guid("11111111-1111-4111-8111-111111111101")
            },
            new
            {
                Id = new Guid("11111111-1111-4111-8111-111111111202"),
                RecordNumber = "ST-2304",
                FullName = "Корнеев Роман Викторович",
                Email = "roman.korneev@example.test",
                Phone = "+7 900 000-01-02",
                PreviousSchool = "Политехнический колледж",
                Qualification = "Диплом СПО, техник-программист",
                GraduationYear = 2023,
                Status = StudentStatus.AcademicLeave,
                StudyGroupId = new Guid("11111111-1111-4111-8111-111111111102")
            },
            new
            {
                Id = new Guid("11111111-1111-4111-8111-111111111203"),
                RecordNumber = "ST-2502",
                FullName = "Лебедева Вера Андреевна",
                Email = "vera.lebedeva@example.test",
                Phone = "+7 900 000-01-03",
                PreviousSchool = "Лицей № 5",
                Qualification = "Аттестат о среднем общем образовании",
                GraduationYear = 2025,
                Status = StudentStatus.Active,
                StudyGroupId = new Guid("11111111-1111-4111-8111-111111111103")
            });
    }
}
