using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class GroupSessionInvitationsAddClientId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionInvitations_ClientAppointments_ClientAppointmentsAppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionInvitations_GroupSessions_GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionInvitations");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionRecordings_GroupSessions_GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionRecordings");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionTokens_GroupSessionInvitations_GroupSessionInvitationsSessionInvitationId",
                schema: "cms",
                table: "GroupSessionTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionTokens_GroupSessions_GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionTokens");

            migrationBuilder.DropIndex(
                name: "IX_GroupSessionTokens_GroupSessionInvitationsSessionInvitationId",
                schema: "cms",
                table: "GroupSessionTokens");

            migrationBuilder.DropIndex(
                name: "IX_GroupSessionTokens_GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionTokens");

            migrationBuilder.DropIndex(
                name: "IX_GroupSessionRecordings_GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionRecordings");

            migrationBuilder.DropIndex(
                name: "IX_GroupSessionInvitations_ClientAppointmentsAppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations");

            migrationBuilder.DropColumn(
                name: "GroupSessionInvitationsSessionInvitationId",
                schema: "cms",
                table: "GroupSessionTokens");

            migrationBuilder.DropColumn(
                name: "GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionTokens");

            migrationBuilder.DropColumn(
                name: "GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionRecordings");

            migrationBuilder.DropColumn(
                name: "ClientAppointmentsAppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations");

            migrationBuilder.RenameColumn(
                name: "GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionInvitations",
                newName: "ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_GroupSessionInvitations_GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionInvitations",
                newName: "IX_GroupSessionInvitations_ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionTokens_SessionId",
                schema: "cms",
                table: "GroupSessionTokens",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionTokens_SessionInvitationId",
                schema: "cms",
                table: "GroupSessionTokens",
                column: "SessionInvitationId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionRecordings_SessionId",
                schema: "cms",
                table: "GroupSessionRecordings",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionInvitations_AppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionInvitations_SessionId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "SessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionInvitations_ClientAppointments_AppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "AppointmentId",
                principalSchema: "pat",
                principalTable: "ClientAppointments",
                principalColumn: "AppointmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionInvitations_ClientInfo_ClientId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "ClientId",
                principalSchema: "pat",
                principalTable: "ClientInfo",
                principalColumn: "ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionInvitations_GroupSessions_SessionId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "SessionId",
                principalSchema: "cms",
                principalTable: "GroupSessions",
                principalColumn: "SessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionRecordings_GroupSessions_SessionId",
                schema: "cms",
                table: "GroupSessionRecordings",
                column: "SessionId",
                principalSchema: "cms",
                principalTable: "GroupSessions",
                principalColumn: "SessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionTokens_GroupSessionInvitations_SessionInvitationId",
                schema: "cms",
                table: "GroupSessionTokens",
                column: "SessionInvitationId",
                principalSchema: "cms",
                principalTable: "GroupSessionInvitations",
                principalColumn: "SessionInvitationId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionTokens_GroupSessions_SessionId",
                schema: "cms",
                table: "GroupSessionTokens",
                column: "SessionId",
                principalSchema: "cms",
                principalTable: "GroupSessions",
                principalColumn: "SessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionInvitations_ClientAppointments_AppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionInvitations_ClientInfo_ClientId",
                schema: "cms",
                table: "GroupSessionInvitations");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionInvitations_GroupSessions_SessionId",
                schema: "cms",
                table: "GroupSessionInvitations");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionRecordings_GroupSessions_SessionId",
                schema: "cms",
                table: "GroupSessionRecordings");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionTokens_GroupSessionInvitations_SessionInvitationId",
                schema: "cms",
                table: "GroupSessionTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupSessionTokens_GroupSessions_SessionId",
                schema: "cms",
                table: "GroupSessionTokens");

            migrationBuilder.DropIndex(
                name: "IX_GroupSessionTokens_SessionId",
                schema: "cms",
                table: "GroupSessionTokens");

            migrationBuilder.DropIndex(
                name: "IX_GroupSessionTokens_SessionInvitationId",
                schema: "cms",
                table: "GroupSessionTokens");

            migrationBuilder.DropIndex(
                name: "IX_GroupSessionRecordings_SessionId",
                schema: "cms",
                table: "GroupSessionRecordings");

            migrationBuilder.DropIndex(
                name: "IX_GroupSessionInvitations_AppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations");

            migrationBuilder.DropIndex(
                name: "IX_GroupSessionInvitations_SessionId",
                schema: "cms",
                table: "GroupSessionInvitations");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                schema: "cms",
                table: "GroupSessionInvitations",
                newName: "GroupSessionsSessionId");

            migrationBuilder.RenameIndex(
                name: "IX_GroupSessionInvitations_ClientId",
                schema: "cms",
                table: "GroupSessionInvitations",
                newName: "IX_GroupSessionInvitations_GroupSessionsSessionId");

            migrationBuilder.AddColumn<int>(
                name: "GroupSessionInvitationsSessionInvitationId",
                schema: "cms",
                table: "GroupSessionTokens",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionTokens",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionRecordings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientAppointmentsAppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations",
                type: "int",
                nullable: true);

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

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionRecordings_GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionRecordings",
                column: "GroupSessionsSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupSessionInvitations_ClientAppointmentsAppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "ClientAppointmentsAppointmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionInvitations_ClientAppointments_ClientAppointmentsAppointmentId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "ClientAppointmentsAppointmentId",
                principalSchema: "pat",
                principalTable: "ClientAppointments",
                principalColumn: "AppointmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionInvitations_GroupSessions_GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionInvitations",
                column: "GroupSessionsSessionId",
                principalSchema: "cms",
                principalTable: "GroupSessions",
                principalColumn: "SessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionRecordings_GroupSessions_GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionRecordings",
                column: "GroupSessionsSessionId",
                principalSchema: "cms",
                principalTable: "GroupSessions",
                principalColumn: "SessionId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionTokens_GroupSessionInvitations_GroupSessionInvitationsSessionInvitationId",
                schema: "cms",
                table: "GroupSessionTokens",
                column: "GroupSessionInvitationsSessionInvitationId",
                principalSchema: "cms",
                principalTable: "GroupSessionInvitations",
                principalColumn: "SessionInvitationId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupSessionTokens_GroupSessions_GroupSessionsSessionId",
                schema: "cms",
                table: "GroupSessionTokens",
                column: "GroupSessionsSessionId",
                principalSchema: "cms",
                principalTable: "GroupSessions",
                principalColumn: "SessionId");
        }
    }
}
