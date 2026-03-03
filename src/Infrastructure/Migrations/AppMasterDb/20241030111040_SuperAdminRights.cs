using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Infrastructure.Migrations.AppMasterDb
{
    /// <inheritdoc />
    public partial class SuperAdminRights : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAuditLogsAccess",
                schema: "dbo",
                table: "SuperAdmin",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDatabaseAccess",
                schema: "dbo",
                table: "SuperAdmin",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFaqListAccess",
                schema: "dbo",
                table: "SuperAdmin",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsLoginLogsAccess",
                schema: "dbo",
                table: "SuperAdmin",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsOrganizationAccess",
                schema: "dbo",
                table: "SuperAdmin",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsOrganizationRequestAccess",
                schema: "dbo",
                table: "SuperAdmin",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSupportAccess",
                schema: "dbo",
                table: "SuperAdmin",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsUsersAccess",
                schema: "dbo",
                table: "SuperAdmin",
                type: "bit",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ImagePath",
                schema: "dbo",
                table: "OrganizationsDetail",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "ContactPersonMobileNo",
                schema: "dbo",
                table: "OrganizationsDetail",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "ContactPersonEmail",
                schema: "dbo",
                table: "OrganizationsDetail",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                schema: "dbo",
                table: "OrganizationsDetail",
                type: "nvarchar(400)",
                maxLength: 400,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<string>(
                name: "UserTimeZone",
                schema: "dbo",
                table: "OrganizationRequest",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VersionId",
                schema: "dbo",
                table: "OrganizationDatabaseDetail",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MasterFAQs",
                schema: "dbo",
                columns: table => new
                {
                    MasterFAQId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Question = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Answer = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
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
                    table.PrimaryKey("PK_MasterFAQs", x => x.MasterFAQId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MasterFAQs",
                schema: "dbo");

            migrationBuilder.DropColumn(
                name: "IsAuditLogsAccess",
                schema: "dbo",
                table: "SuperAdmin");

            migrationBuilder.DropColumn(
                name: "IsDatabaseAccess",
                schema: "dbo",
                table: "SuperAdmin");

            migrationBuilder.DropColumn(
                name: "IsFaqListAccess",
                schema: "dbo",
                table: "SuperAdmin");

            migrationBuilder.DropColumn(
                name: "IsLoginLogsAccess",
                schema: "dbo",
                table: "SuperAdmin");

            migrationBuilder.DropColumn(
                name: "IsOrganizationAccess",
                schema: "dbo",
                table: "SuperAdmin");

            migrationBuilder.DropColumn(
                name: "IsOrganizationRequestAccess",
                schema: "dbo",
                table: "SuperAdmin");

            migrationBuilder.DropColumn(
                name: "IsSupportAccess",
                schema: "dbo",
                table: "SuperAdmin");

            migrationBuilder.DropColumn(
                name: "IsUsersAccess",
                schema: "dbo",
                table: "SuperAdmin");

            migrationBuilder.DropColumn(
                name: "UserTimeZone",
                schema: "dbo",
                table: "OrganizationRequest");

            migrationBuilder.DropColumn(
                name: "VersionId",
                schema: "dbo",
                table: "OrganizationDatabaseDetail");

            migrationBuilder.AlterColumn<string>(
                name: "ImagePath",
                schema: "dbo",
                table: "OrganizationsDetail",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ContactPersonMobileNo",
                schema: "dbo",
                table: "OrganizationsDetail",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ContactPersonEmail",
                schema: "dbo",
                table: "OrganizationsDetail",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                schema: "dbo",
                table: "OrganizationsDetail",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(400)",
                oldMaxLength: 400);
        }
    }
}
