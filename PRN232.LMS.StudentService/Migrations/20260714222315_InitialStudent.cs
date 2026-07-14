using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PRN232.LMS.StudentService.Migrations
{
    /// <inheritdoc />
    public partial class InitialStudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StudentId);
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "StudentId", "DateOfBirth", "Email", "FullName" },
                values: new object[,]
                {
                    { 1, new DateTime(2003, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "student1@gmail.com", "Nguyen Van 1" },
                    { 2, new DateTime(2003, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "student2@gmail.com", "Nguyen Van 2" },
                    { 3, new DateTime(2003, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "student3@gmail.com", "Nguyen Van 3" },
                    { 4, new DateTime(2003, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "student4@gmail.com", "Nguyen Van 4" },
                    { 5, new DateTime(2003, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "student5@gmail.com", "Nguyen Van 5" },
                    { 6, new DateTime(2003, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "student6@gmail.com", "Nguyen Van 6" },
                    { 7, new DateTime(2003, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "student7@gmail.com", "Nguyen Van 7" },
                    { 8, new DateTime(2003, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "student8@gmail.com", "Nguyen Van 8" },
                    { 9, new DateTime(2003, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "student9@gmail.com", "Nguyen Van 9" },
                    { 10, new DateTime(2003, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "student10@gmail.com", "Nguyen Van 10" },
                    { 11, new DateTime(2003, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "student11@gmail.com", "Nguyen Van 11" },
                    { 12, new DateTime(2003, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "student12@gmail.com", "Nguyen Van 12" },
                    { 13, new DateTime(2003, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "student13@gmail.com", "Nguyen Van 13" },
                    { 14, new DateTime(2003, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "student14@gmail.com", "Nguyen Van 14" },
                    { 15, new DateTime(2003, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "student15@gmail.com", "Nguyen Van 15" },
                    { 16, new DateTime(2003, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "student16@gmail.com", "Nguyen Van 16" },
                    { 17, new DateTime(2003, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "student17@gmail.com", "Nguyen Van 17" },
                    { 18, new DateTime(2003, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "student18@gmail.com", "Nguyen Van 18" },
                    { 19, new DateTime(2003, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "student19@gmail.com", "Nguyen Van 19" },
                    { 20, new DateTime(2003, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "student20@gmail.com", "Nguyen Van 20" },
                    { 21, new DateTime(2003, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "student21@gmail.com", "Nguyen Van 21" },
                    { 22, new DateTime(2003, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "student22@gmail.com", "Nguyen Van 22" },
                    { 23, new DateTime(2003, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "student23@gmail.com", "Nguyen Van 23" },
                    { 24, new DateTime(2003, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "student24@gmail.com", "Nguyen Van 24" },
                    { 25, new DateTime(2003, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "student25@gmail.com", "Nguyen Van 25" },
                    { 26, new DateTime(2003, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "student26@gmail.com", "Nguyen Van 26" },
                    { 27, new DateTime(2003, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "student27@gmail.com", "Nguyen Van 27" },
                    { 28, new DateTime(2003, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "student28@gmail.com", "Nguyen Van 28" },
                    { 29, new DateTime(2003, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "student29@gmail.com", "Nguyen Van 29" },
                    { 30, new DateTime(2003, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "student30@gmail.com", "Nguyen Van 30" },
                    { 31, new DateTime(2003, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "student31@gmail.com", "Nguyen Van 31" },
                    { 32, new DateTime(2003, 8, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "student32@gmail.com", "Nguyen Van 32" },
                    { 33, new DateTime(2003, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "student33@gmail.com", "Nguyen Van 33" },
                    { 34, new DateTime(2003, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "student34@gmail.com", "Nguyen Van 34" },
                    { 35, new DateTime(2003, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "student35@gmail.com", "Nguyen Van 35" },
                    { 36, new DateTime(2003, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "student36@gmail.com", "Nguyen Van 36" },
                    { 37, new DateTime(2003, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "student37@gmail.com", "Nguyen Van 37" },
                    { 38, new DateTime(2003, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "student38@gmail.com", "Nguyen Van 38" },
                    { 39, new DateTime(2003, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "student39@gmail.com", "Nguyen Van 39" },
                    { 40, new DateTime(2003, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "student40@gmail.com", "Nguyen Van 40" },
                    { 41, new DateTime(2003, 5, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "student41@gmail.com", "Nguyen Van 41" },
                    { 42, new DateTime(2003, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "student42@gmail.com", "Nguyen Van 42" },
                    { 43, new DateTime(2003, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "student43@gmail.com", "Nguyen Van 43" },
                    { 44, new DateTime(2003, 8, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "student44@gmail.com", "Nguyen Van 44" },
                    { 45, new DateTime(2003, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "student45@gmail.com", "Nguyen Van 45" },
                    { 46, new DateTime(2003, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "student46@gmail.com", "Nguyen Van 46" },
                    { 47, new DateTime(2003, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "student47@gmail.com", "Nguyen Van 47" },
                    { 48, new DateTime(2003, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "student48@gmail.com", "Nguyen Van 48" },
                    { 49, new DateTime(2003, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "student49@gmail.com", "Nguyen Van 49" },
                    { 50, new DateTime(2003, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "student50@gmail.com", "Nguyen Van 50" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
