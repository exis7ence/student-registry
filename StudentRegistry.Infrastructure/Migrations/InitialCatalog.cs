using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using StudentRegistry.Infrastructure.Data;

namespace StudentRegistry.Infrastructure.Migrations;

[DbContext(typeof(CatalogContext))]
[Migration("20261206000100_InitialCatalog")]
public sealed class InitialCatalog : Migration
{
    protected override void Up(MigrationBuilder migration)
    {
        migration.CreateTable(
            name: "Groups",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Code = table.Column<string>(type: "TEXT", maxLength: 24, nullable: false),
                ProgramName = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                AdmissionYear = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Groups", item => item.Id);
            });
        migration.CreateIndex("IX_Groups_Code", "Groups", "Code", unique: true);

        migration.InsertData(
            table: "Groups",
            columns: ["Id", "Code", "ProgramName", "AdmissionYear"],
            columnTypes: ["TEXT", "TEXT", "TEXT", "INTEGER"],
            values: new object?[,]
            {
                { new Guid("11111111-1111-4111-8111-111111111101"), "IS-24", "Информационные системы и технологии", 2024 },
                { new Guid("11111111-1111-4111-8111-111111111102"), "PI-23", "Прикладная информатика", 2023 },
                { new Guid("11111111-1111-4111-8111-111111111103"), "IT-25", "Информатика и вычислительная техника", 2025 }
            });

        migration.CreateTable(
            name: "Students",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                RecordNumber = table.Column<string>(type: "TEXT", maxLength: 24, nullable: false),
                FullName = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                Email = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Phone = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                PreviousSchool = table.Column<string>(type: "TEXT", maxLength: 160, nullable: false),
                Qualification = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                GraduationYear = table.Column<int>(type: "INTEGER", nullable: false),
                Status = table.Column<int>(type: "INTEGER", nullable: false),
                StudyGroupId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Students", item => item.Id);
                table.ForeignKey("FK_Students_Groups_StudyGroupId", item => item.StudyGroupId,
                    "Groups", "Id", onDelete: ReferentialAction.Restrict);
            });
        migration.CreateIndex("IX_Students_RecordNumber", "Students", "RecordNumber", unique: true);
        migration.CreateIndex("IX_Students_StudyGroupId", "Students", "StudyGroupId");

        migration.InsertData(
            table: "Students",
            columns: ["Id", "RecordNumber", "FullName", "Email", "Phone", "PreviousSchool", "Qualification", "GraduationYear", "Status", "StudyGroupId"],
            columnTypes: ["TEXT", "TEXT", "TEXT", "TEXT", "TEXT", "TEXT", "TEXT", "INTEGER", "INTEGER", "TEXT"],
            values: new object?[,]
            {
                { new Guid("11111111-1111-4111-8111-111111111201"), "ST-2401", "Орлова Анна Павловна", "anna.orlova@example.test", "+7 900 000-01-01", "Школа № 12", "Аттестат о среднем общем образовании", 2024, 1, new Guid("11111111-1111-4111-8111-111111111101") },
                { new Guid("11111111-1111-4111-8111-111111111202"), "ST-2304", "Корнеев Роман Викторович", "roman.korneev@example.test", "+7 900 000-01-02", "Политехнический колледж", "Диплом СПО, техник-программист", 2023, 2, new Guid("11111111-1111-4111-8111-111111111102") },
                { new Guid("11111111-1111-4111-8111-111111111203"), "ST-2502", "Лебедева Вера Андреевна", "vera.lebedeva@example.test", "+7 900 000-01-03", "Лицей № 5", "Аттестат о среднем общем образовании", 2025, 1, new Guid("11111111-1111-4111-8111-111111111103") }
            });
    }

    protected override void Down(MigrationBuilder migration)
    {
        migration.DropTable("Students");
        migration.DropTable("Groups");
    }
}
