using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class RecurringAppointment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "RecurringAppointment",
                schema: "org",
                newName: "RecurringAppointment",
                newSchema: "pat");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "RecurringAppointment",
                schema: "pat",
                newName: "RecurringAppointment",
                newSchema: "org");
        }
    }
}
