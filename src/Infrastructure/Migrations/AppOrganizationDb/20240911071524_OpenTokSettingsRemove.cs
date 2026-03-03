using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class OpenTokSettingsRemove : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OpenTokSettings",
                schema: "cms");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OpenTokSettings",
                schema: "cms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    User_CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    User_DeletedByUserId = table.Column<int>(type: "int", nullable: true),
                    APIKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APISecret = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APIUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpenTokSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OpenTokSettings_User_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_OpenTokSettings_User_User_CreatedByUserId",
                        column: x => x.User_CreatedByUserId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_OpenTokSettings_User_User_DeletedByUserId",
                        column: x => x.User_DeletedByUserId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_OpenTokSettings_UpdatedBy",
                schema: "cms",
                table: "OpenTokSettings",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_OpenTokSettings_User_CreatedByUserId",
                schema: "cms",
                table: "OpenTokSettings",
                column: "User_CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_OpenTokSettings_User_DeletedByUserId",
                schema: "cms",
                table: "OpenTokSettings",
                column: "User_DeletedByUserId");
        }
    }
}
