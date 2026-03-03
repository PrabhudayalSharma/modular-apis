using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class ClientInsuranceAndSubscriberInfoLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientInsuranceAndSubscriberInfo_InsuredPersonDetails_InsuredPersonDetailsInsuredPersonId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo");

            migrationBuilder.DropTable(
                name: "ErrorLogs",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_ClientInsuranceAndSubscriberInfo_InsuredPersonDetailsInsuredPersonId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo");

            migrationBuilder.AddColumn<string>(
                name: "Guid",
                schema: "pat",
                table: "InsuredPersonDetails",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VersionId",
                schema: "pat",
                table: "InsuredPersonDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Guid",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VersionId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartTime",
                schema: "pat",
                table: "ClientAppointments",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndTime",
                schema: "pat",
                table: "ClientAppointments",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "ClientInsuranceAndSubscriberInfoLog",
                schema: "pat",
                columns: table => new
                {
                    LogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientInsuranceAndSubscriberInfoId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    InsuranceCompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsuranceCompanyAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsuranceIssueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InsuranceGroupName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsurancePlanName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsuranceIdNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrimaryInsuranceNotes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsClientAndInsuredPersonSame = table.Column<bool>(type: "bit", nullable: true),
                    InsuredPersonDetailsInsuredPersonId = table.Column<int>(type: "int", nullable: true),
                    InsuranceFrontImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsuranceBackImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientInsurancesInfoClientInsurancesInfoId = table.Column<int>(type: "int", nullable: true),
                    InsuranceEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InsuranceID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsuranceTypeId = table.Column<int>(type: "int", nullable: false),
                    Coinsurance = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Copay = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Deductible = table.Column<bool>(type: "bit", nullable: false),
                    InsuranceCompanyId = table.Column<int>(type: "int", nullable: false),
                    ShowInsuredPerson = table.Column<bool>(type: "bit", nullable: true),
                    VersionId = table.Column<int>(type: "int", nullable: true),
                    Guid = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_ClientInsuranceAndSubscriberInfoLog", x => x.LogId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientInsuranceAndSubscriberInfoLog",
                schema: "pat");

            migrationBuilder.DropColumn(
                name: "Guid",
                schema: "pat",
                table: "InsuredPersonDetails");

            migrationBuilder.DropColumn(
                name: "VersionId",
                schema: "pat",
                table: "InsuredPersonDetails");

            migrationBuilder.DropColumn(
                name: "Guid",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo");

            migrationBuilder.DropColumn(
                name: "VersionId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo");

            migrationBuilder.AlterColumn<string>(
                name: "StartTime",
                schema: "pat",
                table: "ClientAppointments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EndTime",
                schema: "pat",
                table: "ClientAppointments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "ErrorLogs",
                schema: "dbo",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    active = table.Column<bool>(type: "bit", nullable: true),
                    created_by = table.Column<int>(type: "int", nullable: false),
                    created_datetime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    error_description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    error_time = table.Column<DateTime>(type: "datetime2", nullable: true),
                    inner_exception = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    modified_by = table.Column<int>(type: "int", nullable: true),
                    modified_datetime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    source = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    stack_trace = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    status_code = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ErrorLogs", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientInsuranceAndSubscriberInfo_InsuredPersonDetailsInsuredPersonId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo",
                column: "InsuredPersonDetailsInsuredPersonId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientInsuranceAndSubscriberInfo_InsuredPersonDetails_InsuredPersonDetailsInsuredPersonId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo",
                column: "InsuredPersonDetailsInsuredPersonId",
                principalSchema: "pat",
                principalTable: "InsuredPersonDetails",
                principalColumn: "InsuredPersonId");
        }
    }
}
