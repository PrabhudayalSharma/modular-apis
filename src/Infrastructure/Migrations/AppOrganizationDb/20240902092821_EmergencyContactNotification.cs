using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class EmergencyContactNotification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientAppointmentHistory_ClientAppointments_AppointmentId",
                schema: "pat",
                table: "ClientAppointmentHistory");

            migrationBuilder.DropTable(
                name: "ClientEmergencyContacts",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "EmargencyContactNotification",
                schema: "org");

            migrationBuilder.DropTable(
                name: "PatientEmergencyContact",
                schema: "org");

            migrationBuilder.DropIndex(
                name: "IX_ClientAppointmentHistory_AppointmentId",
                schema: "pat",
                table: "ClientAppointmentHistory");

            migrationBuilder.CreateTable(
                name: "ClientEmergencyContact",
                schema: "pat",
                columns: table => new
                {
                    ClientEmergencyContactsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RelationshipId = table.Column<int>(type: "int", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_ClientEmergencyContact", x => x.ClientEmergencyContactsId);
                    table.ForeignKey(
                        name: "FK_ClientEmergencyContact_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "OrgGuardianDetailLogs",
                schema: "org",
                columns: table => new
                {
                    LogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuardianId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MiddleInitail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Suffix = table.Column<int>(type: "int", nullable: true),
                    DOB = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RelationshipId = table.Column<int>(type: "int", nullable: true),
                    Phones = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AptOrUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondaryPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_OrgGuardianDetailLogs", x => x.LogId);
                });

            migrationBuilder.CreateTable(
                name: "EmergencyContactNotification",
                schema: "pat",
                columns: table => new
                {
                    EmargencyContactNotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientEmergencyContactsId = table.Column<int>(type: "int", nullable: false),
                    EmailNotification = table.Column<bool>(type: "bit", nullable: false),
                    TextNotification = table.Column<bool>(type: "bit", nullable: false),
                    VoiceCallNotification = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_EmergencyContactNotification", x => x.EmargencyContactNotificationId);
                    table.ForeignKey(
                        name: "FK_EmergencyContactNotification_ClientEmergencyContact_ClientEmergencyContactsId",
                        column: x => x.ClientEmergencyContactsId,
                        principalSchema: "pat",
                        principalTable: "ClientEmergencyContact",
                        principalColumn: "ClientEmergencyContactsId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientEmergencyContact_ClientId",
                schema: "pat",
                table: "ClientEmergencyContact",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyContactNotification_ClientEmergencyContactsId",
                schema: "pat",
                table: "EmergencyContactNotification",
                column: "ClientEmergencyContactsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmergencyContactNotification",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "OrgGuardianDetailLogs",
                schema: "org");

            migrationBuilder.DropTable(
                name: "ClientEmergencyContact",
                schema: "pat");

            migrationBuilder.CreateTable(
                name: "ClientEmergencyContacts",
                schema: "pat",
                columns: table => new
                {
                    ClientEmergencyContactsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RelationshipId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientEmergencyContacts", x => x.ClientEmergencyContactsId);
                    table.ForeignKey(
                        name: "FK_ClientEmergencyContacts_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "PatientEmergencyContact",
                schema: "org",
                columns: table => new
                {
                    PatientEmergencyContactsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RelationshipId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientEmergencyContact", x => x.PatientEmergencyContactsId);
                    table.ForeignKey(
                        name: "FK_PatientEmergencyContact_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "EmargencyContactNotification",
                schema: "org",
                columns: table => new
                {
                    EmargencyContactNotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientEmergencyContactsId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmailNotification = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TextNotification = table.Column<bool>(type: "bit", nullable: false),
                    VoiceCallNotification = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmargencyContactNotification", x => x.EmargencyContactNotificationId);
                    table.ForeignKey(
                        name: "FK_EmargencyContactNotification_PatientEmergencyContact_PatientEmergencyContactsId",
                        column: x => x.PatientEmergencyContactsId,
                        principalSchema: "org",
                        principalTable: "PatientEmergencyContact",
                        principalColumn: "PatientEmergencyContactsId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientAppointmentHistory_AppointmentId",
                schema: "pat",
                table: "ClientAppointmentHistory",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientEmergencyContacts_ClientId",
                schema: "pat",
                table: "ClientEmergencyContacts",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_EmargencyContactNotification_PatientEmergencyContactsId",
                schema: "org",
                table: "EmargencyContactNotification",
                column: "PatientEmergencyContactsId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientEmergencyContact_ClientId",
                schema: "org",
                table: "PatientEmergencyContact",
                column: "ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientAppointmentHistory_ClientAppointments_AppointmentId",
                schema: "pat",
                table: "ClientAppointmentHistory",
                column: "AppointmentId",
                principalSchema: "pat",
                principalTable: "ClientAppointments",
                principalColumn: "AppointmentId");
        }
    }
}
