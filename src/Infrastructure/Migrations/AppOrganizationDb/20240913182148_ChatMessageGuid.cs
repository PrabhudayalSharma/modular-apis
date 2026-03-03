using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class ChatMessageGuid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IsSuperAdmin",
                schema: "spt",
                table: "SupportTicket",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Guid",
                schema: "cms",
                table: "ChatRoomMessage",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSuperAdmin",
                schema: "spt",
                table: "SupportTicket");

            migrationBuilder.DropColumn(
                name: "Guid",
                schema: "cms",
                table: "ChatRoomMessage");
        }
    }
}
