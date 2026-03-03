using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class AddGroupSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GroupSessions",
                schema: "cms",
                columns: table => new
                {
                    SessionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_GroupSessions", x => x.SessionId);
                });

            migrationBuilder.CreateTable(
                name: "GroupSessionInvitations",
                schema: "cms",
                columns: table => new
                {
                    SessionInvitationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    InvitaionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    GroupSessionsSessionId = table.Column<int>(type: "int", nullable: true),
                    ClientAppointmentsAppointmentId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_GroupSessionInvitations", x => x.SessionInvitationId);
                    table.ForeignKey(
                        name: "FK_GroupSessionInvitations_ClientAppointments_ClientAppointmentsAppointmentId",
                        column: x => x.ClientAppointmentsAppointmentId,
                        principalSchema: "pat",
                        principalTable: "ClientAppointments",
                        principalColumn: "AppointmentId");
                    table.ForeignKey(
                        name: "FK_GroupSessionInvitations_GroupSessions_GroupSessionsSessionId",
                        column: x => x.GroupSessionsSessionId,
                        principalSchema: "cms",
                        principalTable: "GroupSessions",
                        principalColumn: "SessionId");
                    table.ForeignKey(
                        name: "FK_GroupSessionInvitations_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "GroupSessionRecordings",
                schema: "cms",
                columns: table => new
                {
                    SessionRecordingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    ArchiveId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    GroupSessionsSessionId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_GroupSessionRecordings", x => x.SessionRecordingId);
                    table.ForeignKey(
                        name: "FK_GroupSessionRecordings_GroupSessions_GroupSessionsSessionId",
                        column: x => x.GroupSessionsSessionId,
                        principalSchema: "cms",
                        principalTable: "GroupSessions",
                        principalColumn: "SessionId");
                });

            migrationBuilder.CreateTable(
                name: "GroupSessionTokens",
                schema: "cms",
                columns: table => new
                {
                    SessionTokenId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    SessionInvitationId = table.Column<int>(type: "int", nullable: true),
                    TokenKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TokenExpiry = table.Column<double>(type: "float", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    GroupSessionsSessionId = table.Column<int>(type: "int", nullable: true),
                    GroupSessionInvitationsSessionInvitationId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_GroupSessionTokens", x => x.SessionTokenId);
                    table.ForeignKey(
                        name: "FK_GroupSessionTokens_GroupSessionInvitations_GroupSessionInvitationsSessionInvitationId",
                        column: x => x.GroupSessionInvitationsSessionInvitationId,
                        principalSchema: "cms",
                        principalTable: "GroupSessionInvitations",
                        principalColumn: "SessionInvitationId");
                    table.ForeignKey(
                        name: "FK_GroupSessionTokens_GroupSessions_GroupSessionsSessionId",
                        column: x => x.GroupSessionsSessionId,
                        principalSchema: "cms",
                        principalTable: "GroupSessions",
                        principalColumn: "SessionId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionInvitations_ClientAppointmentsAppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "ClientAppointmentsAppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionInvitations_GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "GroupSessionsSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionInvitations_UserId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionRecordings_GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionRecordings",
                column: "GroupSessionsSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionTokens_GroupSessionInvitationsSessionInvitationId",
                schema: "cms",
                table: "GroupSessionTokens",
                column: "GroupSessionInvitationsSessionInvitationId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionTokens_GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionTokens",
                column: "GroupSessionsSessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GroupSessionRecordings",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "GroupSessionTokens",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "GroupSessionInvitations",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "GroupSessions",
                schema: "cms");
        }
    }
}
