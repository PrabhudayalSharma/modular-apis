using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class GroupAttendaceSetting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrgGroupAttendanceSetting",
                schema: "org",
                columns: table => new
                {
                    GroupAttendanceSettingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupAssessmentId = table.Column<int>(type: "int", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SystemStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrimaryCode = table.Column<int>(type: "int", nullable: false),
                    CPTCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Charge = table.Column<int>(type: "int", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServiceUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Modifier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddOnCode = table.Column<int>(type: "int", nullable: true),
                    AddOnCPTCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddOnCharge = table.Column<int>(type: "int", nullable: false),
                    AddOnUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddOnServiceUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddOnModifier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoteTemplate = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgGroupAttendanceSetting", x => x.GroupAttendanceSettingId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrgGroupAttendanceSetting",
                schema: "org");
        }
    }
}
