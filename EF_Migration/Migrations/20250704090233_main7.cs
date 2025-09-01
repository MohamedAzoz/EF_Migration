using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF_Migration.Migrations
{
    /// <inheritdoc />
    public partial class main7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sections_Schedules_ScheduleId",
                table: "Sections");

            migrationBuilder.DropForeignKey(
                name: "FK_Sections_Students_StudentId",
                table: "Sections");

            migrationBuilder.DropIndex(
                name: "IX_Sections_ScheduleId",
                table: "Sections");

            migrationBuilder.DropIndex(
                name: "IX_Sections_StudentId",
                table: "Sections");

            migrationBuilder.DropColumn(
                name: "ScheduleId",
                table: "Sections");

            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "Sections");

            migrationBuilder.CreateTable(
                name: "ScheduleSection",
                columns: table => new
                {
                    SchedulesId = table.Column<int>(type: "int", nullable: false),
                    SectionsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduleSection", x => new { x.SchedulesId, x.SectionsId });
                    table.ForeignKey(
                        name: "FK_ScheduleSection_Schedules_SchedulesId",
                        column: x => x.SchedulesId,
                        principalTable: "Schedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ScheduleSection_Sections_SectionsId",
                        column: x => x.SectionsId,
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SectionStudent",
                columns: table => new
                {
                    SectionsId = table.Column<int>(type: "int", nullable: false),
                    StudentsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SectionStudent", x => new { x.SectionsId, x.StudentsId });
                    table.ForeignKey(
                        name: "FK_SectionStudent_Sections_SectionsId",
                        column: x => x.SectionsId,
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SectionStudent_Students_StudentsId",
                        column: x => x.StudentsId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SectionSchedules_SectionId",
                table: "SectionSchedules",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleSection_SectionsId",
                table: "ScheduleSection",
                column: "SectionsId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionStudent_StudentsId",
                table: "SectionStudent",
                column: "StudentsId");

            migrationBuilder.AddForeignKey(
                name: "FK_SectionSchedules_Sections_SectionId",
                table: "SectionSchedules",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SectionSchedules_Sections_SectionId",
                table: "SectionSchedules");

            migrationBuilder.DropTable(
                name: "ScheduleSection");

            migrationBuilder.DropTable(
                name: "SectionStudent");

            migrationBuilder.DropIndex(
                name: "IX_SectionSchedules_SectionId",
                table: "SectionSchedules");

            migrationBuilder.AddColumn<int>(
                name: "ScheduleId",
                table: "Sections",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StudentId",
                table: "Sections",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ScheduleId", "StudentId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ScheduleId", "StudentId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ScheduleId", "StudentId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ScheduleId", "StudentId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ScheduleId", "StudentId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "ScheduleId", "StudentId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ScheduleId", "StudentId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "ScheduleId", "StudentId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ScheduleId", "StudentId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "ScheduleId", "StudentId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ScheduleId", "StudentId" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_Sections_ScheduleId",
                table: "Sections",
                column: "ScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_Sections_StudentId",
                table: "Sections",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sections_Schedules_ScheduleId",
                table: "Sections",
                column: "ScheduleId",
                principalTable: "Schedules",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Sections_Students_StudentId",
                table: "Sections",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id");
        }
    }
}
