using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LMS_Identity.Migrations
{
    /// <inheritdoc />
    public partial class InitialIdentityCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LMS_Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ProfilePicturePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ManagerId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LMS_Users", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_LMS_Users_LMS_Users_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "LMS_Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "LMS_RefreshTokens",
                columns: table => new
                {
                    RefreshTokenId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LMS_RefreshTokens", x => x.RefreshTokenId);
                    table.ForeignKey(
                        name: "FK_LMS_RefreshTokens_LMS_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "LMS_Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LMS_RefreshTokens_TokenHash",
                table: "LMS_RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LMS_RefreshTokens_UserId",
                table: "LMS_RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_LMS_Users_Email",
                table: "LMS_Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LMS_Users_ManagerId",
                table: "LMS_Users",
                column: "ManagerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LMS_RefreshTokens");

            migrationBuilder.DropTable(
                name: "LMS_Users");
        }
    }
}
