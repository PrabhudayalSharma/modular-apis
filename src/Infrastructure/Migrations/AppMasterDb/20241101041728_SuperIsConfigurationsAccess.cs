using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations.AppMasterDb
{
    /// <inheritdoc />
    public partial class SuperIsConfigurationsAccess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsConfigurationsAccess",
                schema: "dbo",
                table: "SuperAdmin",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsConfigurationsAccess",
                schema: "dbo",
                table: "SuperAdmin");
        }
    }
}
