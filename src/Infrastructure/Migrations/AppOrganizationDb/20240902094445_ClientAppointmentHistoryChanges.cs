using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class ClientAppointmentHistoryChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ClientAppointmentHistory_AppointmentId",
                schema: "pat",
                table: "ClientAppointmentHistory",
                column: "AppointmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientAppointmentHistory_ClientAppointments_AppointmentId",
                schema: "pat",
                table: "ClientAppointmentHistory",
                column: "AppointmentId",
                principalSchema: "pat",
                principalTable: "ClientAppointments",
                principalColumn: "AppointmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientAppointmentHistory_ClientAppointments_AppointmentId",
                schema: "pat",
                table: "ClientAppointmentHistory");

            migrationBuilder.DropIndex(
                name: "IX_ClientAppointmentHistory_AppointmentId",
                schema: "pat",
                table: "ClientAppointmentHistory");
        }
    }
}
