using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS_Leave_Configuration.Migrations
{
    /// <inheritdoc />
    public partial class LeaveConfiguartionDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LMS_CalenderYears",
                columns: table => new
                {
                    CalendarYearId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CalendarYearName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateTime>(type: "date", nullable: false),
                    EndDate = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LMS_CalenderYears", x => x.CalendarYearId);
                });

            migrationBuilder.CreateTable(
                name: "LMS_LeaveType",
                columns: table => new
                {
                    LeaveTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CssClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LMS_LeaveType", x => x.LeaveTypeId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LMS_CalenderYears_CalendarYearName",
                table: "LMS_CalenderYears",
                column: "CalendarYearName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LMS_LeaveType_TypeName",
                table: "LMS_LeaveType",
                column: "TypeName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LMS_CalenderYears");

            migrationBuilder.DropTable(
                name: "LMS_LeaveType");
        }
    }
}
