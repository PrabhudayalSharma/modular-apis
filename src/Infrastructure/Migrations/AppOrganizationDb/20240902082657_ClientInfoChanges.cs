using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class ClientInfoChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionInvitations_PatientAppointment_AppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionInvitations_PatientAppointment_InvitedAppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations");

            migrationBuilder.DropTable(
                name: "PatientAppointmentHistory",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "PatientAppointment",
                schema: "pat");

            migrationBuilder.DropColumn(
                name: "PatientId",
                schema: "pat",
                table: "ClientAppointments");

            migrationBuilder.RenameColumn(
                name: "StaffId",
                schema: "pat",
                table: "ClientAppointments",
                newName: "OrgMemberId");

            migrationBuilder.AlterColumn<int>(
                name: "OrgFacilitiesSetupId",
                schema: "org",
                table: "OrgFacilitySetupPayToAddress",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "ClientAppointmentHistory",
                schema: "pat",
                columns: table => new
                {
                    AppointmentHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    OrgMemberId = table.Column<int>(type: "int", nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RescheduleCharge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EndTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_ClientAppointmentHistory", x => x.AppointmentHistoryId);
                    table.ForeignKey(
                        name: "FK_ClientAppointmentHistory_ClientAppointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalSchema: "pat",
                        principalTable: "ClientAppointments",
                        principalColumn: "AppointmentId");
                    table.ForeignKey(
                        name: "FK_ClientAppointmentHistory_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_ClientAppointmentHistory_OrgMemberInfo_OrgMemberId",
                        column: x => x.OrgMemberId,
                        principalSchema: "org",
                        principalTable: "OrgMemberInfo",
                        principalColumn: "OrgMemberId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientAppointments_OrgMemberId",
                schema: "pat",
                table: "ClientAppointments",
                column: "OrgMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientAppointmentHistory_AppointmentId",
                schema: "pat",
                table: "ClientAppointmentHistory",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientAppointmentHistory_ClientId",
                schema: "pat",
                table: "ClientAppointmentHistory",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientAppointmentHistory_OrgMemberId",
                schema: "pat",
                table: "ClientAppointmentHistory",
                column: "OrgMemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientAppointments_OrgMemberInfo_OrgMemberId",
                schema: "pat",
                table: "ClientAppointments",
                column: "OrgMemberId",
                principalSchema: "org",
                principalTable: "OrgMemberInfo",
                principalColumn: "OrgMemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionInvitations_ClientAppointments_AppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "AppointmentId",
                principalSchema: "pat",
                principalTable: "ClientAppointments",
                principalColumn: "AppointmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionInvitations_ClientAppointments_InvitedAppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "InvitedAppointmentId",
                principalSchema: "pat",
                principalTable: "ClientAppointments",
                principalColumn: "AppointmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientAppointments_OrgMemberInfo_OrgMemberId",
                schema: "pat",
                table: "ClientAppointments");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionInvitations_ClientAppointments_AppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionInvitations_ClientAppointments_InvitedAppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations");

            migrationBuilder.DropTable(
                name: "ClientAppointmentHistory",
                schema: "pat");

            migrationBuilder.DropIndex(
                name: "IX_ClientAppointments_OrgMemberId",
                schema: "pat",
                table: "ClientAppointments");

            migrationBuilder.RenameColumn(
                name: "OrgMemberId",
                schema: "pat",
                table: "ClientAppointments",
                newName: "StaffId");

            migrationBuilder.AlterColumn<int>(
                name: "OrgFacilitiesSetupId",
                schema: "org",
                table: "OrgFacilitySetupPayToAddress",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PatientId",
                schema: "pat",
                table: "ClientAppointments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PatientAppointment",
                schema: "pat",
                columns: table => new
                {
                    AppointmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    AppointmentTypeId = table.Column<int>(type: "int", nullable: true),
                    ConsultFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OrgMemberUserId = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    PaymentType = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatustId = table.Column<int>(type: "int", nullable: false),
                    isInsurance = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientAppointment", x => x.AppointmentId);
                    table.ForeignKey(
                        name: "FK_PatientAppointment_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "PatientAppointmentHistory",
                schema: "pat",
                columns: table => new
                {
                    AppointmentHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    OrgMemberId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RescheduleCharge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientAppointmentHistory", x => x.AppointmentHistoryId);
                    table.ForeignKey(
                        name: "FK_PatientAppointmentHistory_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_PatientAppointmentHistory_OrgMemberInfo_OrgMemberId",
                        column: x => x.OrgMemberId,
                        principalSchema: "org",
                        principalTable: "OrgMemberInfo",
                        principalColumn: "OrgMemberId");
                    table.ForeignKey(
                        name: "FK_PatientAppointmentHistory_PatientAppointment_AppointmentId",
                        column: x => x.AppointmentId,
                        principalSchema: "pat",
                        principalTable: "PatientAppointment",
                        principalColumn: "AppointmentId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointment_ClientId",
                schema: "pat",
                table: "PatientAppointment",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointmentHistory_AppointmentId",
                schema: "pat",
                table: "PatientAppointmentHistory",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointmentHistory_ClientId",
                schema: "pat",
                table: "PatientAppointmentHistory",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointmentHistory_OrgMemberId",
                schema: "pat",
                table: "PatientAppointmentHistory",
                column: "OrgMemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionInvitations_PatientAppointment_AppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "AppointmentId",
                principalSchema: "pat",
                principalTable: "PatientAppointment",
                principalColumn: "AppointmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionInvitations_PatientAppointment_InvitedAppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "InvitedAppointmentId",
                principalSchema: "pat",
                principalTable: "PatientAppointment",
                principalColumn: "AppointmentId");
        }
    }
}
