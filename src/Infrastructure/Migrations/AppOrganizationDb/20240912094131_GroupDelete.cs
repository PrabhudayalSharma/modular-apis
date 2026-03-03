using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class GroupDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GroupSessionInvitations",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "TelehealthSessionDetails",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "TelehealthTokenDetails",
                schema: "cms");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GroupSessionInvitations",
                schema: "cms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    InvitedAppointmentId = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    User_CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    User_DeletedByUserId = table.Column<int>(type: "int", nullable: true),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InvitaionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    SessionId = table.Column<int>(type: "int", nullable: true),
                    SessionMode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupSessionInvitations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GroupSessionInvitations_ClientAppointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalSchema: "pat",
                        principalTable: "ClientAppointments",
                        principalColumn: "AppointmentId");
                    table.ForeignKey(
                        name: "FK_GroupSessionInvitations_ClientAppointments_InvitedAppointmentId",
                        column: x => x.InvitedAppointmentId,
                        principalSchema: "pat",
                        principalTable: "ClientAppointments",
                        principalColumn: "AppointmentId");
                    table.ForeignKey(
                        name: "FK_GroupSessionInvitations_User_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_GroupSessionInvitations_User_UserID",
                        column: x => x.UserID,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_GroupSessionInvitations_User_User_CreatedByUserId",
                        column: x => x.User_CreatedByUserId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_GroupSessionInvitations_User_User_DeletedByUserId",
                        column: x => x.User_DeletedByUserId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "TelehealthSessionDetails",
                schema: "cms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientID = table.Column<int>(type: "int", nullable: true),
                    StaffId = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    User_CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    User_DeletedByUserId = table.Column<int>(type: "int", nullable: true),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    SessionID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TelehealthSessionDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TelehealthSessionDetails_User_PatientID",
                        column: x => x.PatientID,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_TelehealthSessionDetails_User_StaffId",
                        column: x => x.StaffId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_TelehealthSessionDetails_User_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_TelehealthSessionDetails_User_User_CreatedByUserId",
                        column: x => x.User_CreatedByUserId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_TelehealthSessionDetails_User_User_DeletedByUserId",
                        column: x => x.User_DeletedByUserId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "TelehealthTokenDetails",
                schema: "cms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    User_CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    User_DeletedByUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InvitationId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsStaffToken = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    TelehealthSessionDetailID = table.Column<int>(type: "int", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TokenExpiry = table.Column<double>(type: "float", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TelehealthTokenDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TelehealthTokenDetails_User_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_TelehealthTokenDetails_User_User_CreatedByUserId",
                        column: x => x.User_CreatedByUserId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_TelehealthTokenDetails_User_User_DeletedByUserId",
                        column: x => x.User_DeletedByUserId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionInvitations_AppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionInvitations_InvitedAppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "InvitedAppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionInvitations_UpdatedBy",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionInvitations_User_CreatedByUserId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "User_CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionInvitations_User_DeletedByUserId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "User_DeletedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionInvitations_UserID",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_TelehealthSessionDetails_PatientID",
                schema: "cms",
                table: "TelehealthSessionDetails",
                column: "PatientID");

            migrationBuilder.CreateIndex(
                name: "IX_TelehealthSessionDetails_StaffId",
                schema: "cms",
                table: "TelehealthSessionDetails",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_TelehealthSessionDetails_UpdatedBy",
                schema: "cms",
                table: "TelehealthSessionDetails",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_TelehealthSessionDetails_User_CreatedByUserId",
                schema: "cms",
                table: "TelehealthSessionDetails",
                column: "User_CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TelehealthSessionDetails_User_DeletedByUserId",
                schema: "cms",
                table: "TelehealthSessionDetails",
                column: "User_DeletedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TelehealthTokenDetails_UpdatedBy",
                schema: "cms",
                table: "TelehealthTokenDetails",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_TelehealthTokenDetails_User_CreatedByUserId",
                schema: "cms",
                table: "TelehealthTokenDetails",
                column: "User_CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TelehealthTokenDetails_User_DeletedByUserId",
                schema: "cms",
                table: "TelehealthTokenDetails",
                column: "User_DeletedByUserId");
        }
    }
}
