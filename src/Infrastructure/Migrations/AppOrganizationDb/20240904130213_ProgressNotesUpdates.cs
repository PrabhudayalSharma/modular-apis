using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class ProgressNotesUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DischargeNote_prog_ProgressNotesId",
                schema: "prog",
                table: "DischargeNote");

            migrationBuilder.DropForeignKey(
                name: "FK_LateCancellation_prog_ProgressNotesId",
                schema: "prog",
                table: "LateCancellation");

            migrationBuilder.DropForeignKey(
                name: "FK_PsychiatricEvaluationTable_prog_ProgressNotesId",
                schema: "prog",
                table: "PsychiatricEvaluationTable");

            migrationBuilder.DropForeignKey(
                name: "FK_PsychiatricProgressNote_prog_ProgressNotesId",
                schema: "prog",
                table: "PsychiatricProgressNote");

            migrationBuilder.DropForeignKey(
                name: "FK_TelephoneEncounterNote_prog_ProgressNotesId",
                schema: "prog",
                table: "TelephoneEncounterNote");

            migrationBuilder.DropForeignKey(
                name: "FK_TherapyIntakeNotes_prog_ProgressNotesId",
                schema: "prog",
                table: "TherapyIntakeNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_TherapyProgressNotes_prog_ProgressNotesId",
                schema: "prog",
                table: "TherapyProgressNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_TreatmentFocus_prog_ProgressNoteId",
                schema: "prog",
                table: "TreatmentFocus");

            migrationBuilder.DropForeignKey(
                name: "FK_TreatmentGoal_prog_ProgressNoteId",
                schema: "prog",
                table: "TreatmentGoal");

            migrationBuilder.DropTable(
                name: "prog",
                schema: "prog");

            migrationBuilder.AddColumn<bool>(
                name: "IsCancelNote",
                schema: "org",
                table: "Procedure",
                type: "bit",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MailingZipCode",
                schema: "pat",
                table: "ClientMailingAddress",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "MailingCityName",
                schema: "pat",
                table: "ClientMailingAddress",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "MailingAptOrUnit",
                schema: "pat",
                table: "ClientMailingAddress",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "MailingAddress",
                schema: "pat",
                table: "ClientMailingAddress",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.CreateTable(
                name: "ClientAddressContactInfoLog",
                schema: "pat",
                columns: table => new
                {
                    LogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientAddressContactInfoId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    PrimaryAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AptOrUnit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CityName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ClientAddressContactInfoLog", x => x.LogId);
                });

            migrationBuilder.CreateTable(
                name: "ClientContactInfoLog",
                schema: "pat",
                columns: table => new
                {
                    LogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientContactInfoId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ContactTypeId = table.Column<int>(type: "int", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreferenceId = table.Column<int>(type: "int", nullable: true),
                    PrimaryEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecondaryEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentRemindersId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondaryPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecondaryContactTypeId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ClientContactInfoLog", x => x.LogId);
                });

            migrationBuilder.CreateTable(
                name: "ClientMailingAddressLog",
                schema: "pat",
                columns: table => new
                {
                    LogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientMailingAddressId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    MailingAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MailingAptOrUnit = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MailingCityName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MailingStateId = table.Column<int>(type: "int", nullable: true),
                    MailingZipCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SameAsPrimaryAddress = table.Column<bool>(type: "bit", nullable: true),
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
                    table.PrimaryKey("PK_ClientMailingAddressLog", x => x.LogId);
                });

            migrationBuilder.CreateTable(
                name: "ProgressNotes",
                schema: "prog",
                columns: table => new
                {
                    ProgressNotesId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProgressNotesTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProgressNotesDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProgressNoteTypeId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ProviderId = table.Column<int>(type: "int", nullable: true),
                    CPTCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    RecurringAppointmentId = table.Column<int>(type: "int", nullable: true),
                    AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    SignOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevisitId = table.Column<int>(type: "int", nullable: true),
                    CoProviderId = table.Column<int>(type: "int", nullable: true),
                    CoSignOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsCoSign = table.Column<bool>(type: "bit", nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SignByType = table.Column<int>(type: "int", nullable: true),
                    VersionId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ProgressNotes", x => x.ProgressNotesId);
                    table.ForeignKey(
                        name: "FK_ProgressNotes_ClientAppointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalSchema: "pat",
                        principalTable: "ClientAppointments",
                        principalColumn: "AppointmentId");
                    table.ForeignKey(
                        name: "FK_ProgressNotes_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_ProgressNotes_OrgMemberInfo_ProviderId",
                        column: x => x.ProviderId,
                        principalSchema: "org",
                        principalTable: "OrgMemberInfo",
                        principalColumn: "OrgMemberId");
                    table.ForeignKey(
                        name: "FK_ProgressNotes_RecurringAppointment_RecurringAppointmentId",
                        column: x => x.RecurringAppointmentId,
                        principalSchema: "org",
                        principalTable: "RecurringAppointment",
                        principalColumn: "RecurringAppointmentId");
                });

            migrationBuilder.CreateTable(
                name: "ProgressNotesLog",
                schema: "prog",
                columns: table => new
                {
                    ProgressNotesLogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: false),
                    ProgressNotesTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProgressNotesDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProgressNoteTypeId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ProviderId = table.Column<int>(type: "int", nullable: true),
                    CPTCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    RecurringAppointmentId = table.Column<int>(type: "int", nullable: true),
                    AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    SignOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevisitId = table.Column<int>(type: "int", nullable: true),
                    CoProviderId = table.Column<int>(type: "int", nullable: true),
                    CoSignOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsCoSign = table.Column<bool>(type: "bit", nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SignByType = table.Column<int>(type: "int", nullable: true),
                    VersionId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ProgressNotesLog", x => x.ProgressNotesLogId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProgressNotes_AppointmentId",
                schema: "prog",
                table: "ProgressNotes",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProgressNotes_ClientId",
                schema: "prog",
                table: "ProgressNotes",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ProgressNotes_ProviderId",
                schema: "prog",
                table: "ProgressNotes",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_ProgressNotes_RecurringAppointmentId",
                schema: "prog",
                table: "ProgressNotes",
                column: "RecurringAppointmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_DischargeNote_ProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "DischargeNote",
                column: "ProgressNotesId",
                principalSchema: "prog",
                principalTable: "ProgressNotes",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_LateCancellation_ProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "LateCancellation",
                column: "ProgressNotesId",
                principalSchema: "prog",
                principalTable: "ProgressNotes",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_PsychiatricEvaluationTable_ProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "PsychiatricEvaluationTable",
                column: "ProgressNotesId",
                principalSchema: "prog",
                principalTable: "ProgressNotes",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_PsychiatricProgressNote_ProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "PsychiatricProgressNote",
                column: "ProgressNotesId",
                principalSchema: "prog",
                principalTable: "ProgressNotes",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_TelephoneEncounterNote_ProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "TelephoneEncounterNote",
                column: "ProgressNotesId",
                principalSchema: "prog",
                principalTable: "ProgressNotes",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_TherapyIntakeNotes_ProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "TherapyIntakeNotes",
                column: "ProgressNotesId",
                principalSchema: "prog",
                principalTable: "ProgressNotes",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_TherapyProgressNotes_ProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "TherapyProgressNotes",
                column: "ProgressNotesId",
                principalSchema: "prog",
                principalTable: "ProgressNotes",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_TreatmentFocus_ProgressNotes_ProgressNoteId",
                schema: "prog",
                table: "TreatmentFocus",
                column: "ProgressNoteId",
                principalSchema: "prog",
                principalTable: "ProgressNotes",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_TreatmentGoal_ProgressNotes_ProgressNoteId",
                schema: "prog",
                table: "TreatmentGoal",
                column: "ProgressNoteId",
                principalSchema: "prog",
                principalTable: "ProgressNotes",
                principalColumn: "ProgressNotesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DischargeNote_ProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "DischargeNote");

            migrationBuilder.DropForeignKey(
                name: "FK_LateCancellation_ProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "LateCancellation");

            migrationBuilder.DropForeignKey(
                name: "FK_PsychiatricEvaluationTable_ProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "PsychiatricEvaluationTable");

            migrationBuilder.DropForeignKey(
                name: "FK_PsychiatricProgressNote_ProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "PsychiatricProgressNote");

            migrationBuilder.DropForeignKey(
                name: "FK_TelephoneEncounterNote_ProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "TelephoneEncounterNote");

            migrationBuilder.DropForeignKey(
                name: "FK_TherapyIntakeNotes_ProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "TherapyIntakeNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_TherapyProgressNotes_ProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "TherapyProgressNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_TreatmentFocus_ProgressNotes_ProgressNoteId",
                schema: "prog",
                table: "TreatmentFocus");

            migrationBuilder.DropForeignKey(
                name: "FK_TreatmentGoal_ProgressNotes_ProgressNoteId",
                schema: "prog",
                table: "TreatmentGoal");

            migrationBuilder.DropTable(
                name: "ClientAddressContactInfoLog",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "ClientContactInfoLog",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "ClientMailingAddressLog",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "ProgressNotes",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "ProgressNotesLog",
                schema: "prog");

            migrationBuilder.DropColumn(
                name: "IsCancelNote",
                schema: "org",
                table: "Procedure");

            migrationBuilder.AlterColumn<string>(
                name: "MailingZipCode",
                schema: "pat",
                table: "ClientMailingAddress",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MailingCityName",
                schema: "pat",
                table: "ClientMailingAddress",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MailingAptOrUnit",
                schema: "pat",
                table: "ClientMailingAddress",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MailingAddress",
                schema: "pat",
                table: "ClientMailingAddress",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "prog",
                schema: "prog",
                columns: table => new
                {
                    ProgressNotesId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ProviderId = table.Column<int>(type: "int", nullable: true),
                    RecurringAppointmentId = table.Column<int>(type: "int", nullable: true),
                    AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CPTCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CoProviderId = table.Column<int>(type: "int", nullable: true),
                    CoSignOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsCoSign = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    ProgressNoteTypeId = table.Column<int>(type: "int", nullable: false),
                    ProgressNotesDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProgressNotesTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RevisitId = table.Column<int>(type: "int", nullable: true),
                    SignByType = table.Column<int>(type: "int", nullable: true),
                    SignOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prog", x => x.ProgressNotesId);
                    table.ForeignKey(
                        name: "FK_prog_ClientAppointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalSchema: "pat",
                        principalTable: "ClientAppointments",
                        principalColumn: "AppointmentId");
                    table.ForeignKey(
                        name: "FK_prog_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_prog_OrgMemberInfo_ProviderId",
                        column: x => x.ProviderId,
                        principalSchema: "org",
                        principalTable: "OrgMemberInfo",
                        principalColumn: "OrgMemberId");
                    table.ForeignKey(
                        name: "FK_prog_RecurringAppointment_RecurringAppointmentId",
                        column: x => x.RecurringAppointmentId,
                        principalSchema: "org",
                        principalTable: "RecurringAppointment",
                        principalColumn: "RecurringAppointmentId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_prog_AppointmentId",
                schema: "prog",
                table: "prog",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_prog_ClientId",
                schema: "prog",
                table: "prog",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_prog_ProviderId",
                schema: "prog",
                table: "prog",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_prog_RecurringAppointmentId",
                schema: "prog",
                table: "prog",
                column: "RecurringAppointmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_DischargeNote_prog_ProgressNotesId",
                schema: "prog",
                table: "DischargeNote",
                column: "ProgressNotesId",
                principalSchema: "prog",
                principalTable: "prog",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_LateCancellation_prog_ProgressNotesId",
                schema: "prog",
                table: "LateCancellation",
                column: "ProgressNotesId",
                principalSchema: "prog",
                principalTable: "prog",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_PsychiatricEvaluationTable_prog_ProgressNotesId",
                schema: "prog",
                table: "PsychiatricEvaluationTable",
                column: "ProgressNotesId",
                principalSchema: "prog",
                principalTable: "prog",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_PsychiatricProgressNote_prog_ProgressNotesId",
                schema: "prog",
                table: "PsychiatricProgressNote",
                column: "ProgressNotesId",
                principalSchema: "prog",
                principalTable: "prog",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_TelephoneEncounterNote_prog_ProgressNotesId",
                schema: "prog",
                table: "TelephoneEncounterNote",
                column: "ProgressNotesId",
                principalSchema: "prog",
                principalTable: "prog",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_TherapyIntakeNotes_prog_ProgressNotesId",
                schema: "prog",
                table: "TherapyIntakeNotes",
                column: "ProgressNotesId",
                principalSchema: "prog",
                principalTable: "prog",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_TherapyProgressNotes_prog_ProgressNotesId",
                schema: "prog",
                table: "TherapyProgressNotes",
                column: "ProgressNotesId",
                principalSchema: "prog",
                principalTable: "prog",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_TreatmentFocus_prog_ProgressNoteId",
                schema: "prog",
                table: "TreatmentFocus",
                column: "ProgressNoteId",
                principalSchema: "prog",
                principalTable: "prog",
                principalColumn: "ProgressNotesId");

            migrationBuilder.AddForeignKey(
                name: "FK_TreatmentGoal_prog_ProgressNoteId",
                schema: "prog",
                table: "TreatmentGoal",
                column: "ProgressNoteId",
                principalSchema: "prog",
                principalTable: "prog",
                principalColumn: "ProgressNotesId");
        }
    }
}
