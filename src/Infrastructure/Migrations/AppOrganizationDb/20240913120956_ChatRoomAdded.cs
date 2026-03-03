using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class ChatRoomAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContactPersonEmail",
                schema: "spt",
                table: "SupportTicket",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPersonName",
                schema: "spt",
                table: "SupportTicket",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPersonPhone",
                schema: "spt",
                table: "SupportTicket",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ChatRoom",
                schema: "cms",
                columns: table => new
                {
                    ChatRoomId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ChatRoom", x => x.ChatRoomId);
                    table.ForeignKey(
                        name: "FK_ChatRoom_ClientAppointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalSchema: "pat",
                        principalTable: "ClientAppointments",
                        principalColumn: "AppointmentId");
                });

            migrationBuilder.CreateTable(
                name: "ChatRoomMessage",
                schema: "cms",
                columns: table => new
                {
                    MessageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    FromUserId = table.Column<int>(type: "int", nullable: false),
                    RoomMessage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    IsMessage = table.Column<bool>(type: "bit", nullable: true),
                    IsRecording = table.Column<bool>(type: "bit", nullable: true),
                    IsFile = table.Column<bool>(type: "bit", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MessageDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_ChatRoomMessage", x => x.MessageId);
                    table.ForeignKey(
                        name: "FK_ChatRoomMessage_ChatRoom_RoomId",
                        column: x => x.RoomId,
                        principalSchema: "cms",
                        principalTable: "ChatRoom",
                        principalColumn: "ChatRoomId");
                    table.ForeignKey(
                        name: "FK_ChatRoomMessage_User_FromUserId",
                        column: x => x.FromUserId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "ChatRoomUser",
                schema: "cms",
                columns: table => new
                {
                    ChatRoomUserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    ChatUserId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_ChatRoomUser", x => x.ChatRoomUserId);
                    table.ForeignKey(
                        name: "FK_ChatRoomUser_ChatRoom_RoomId",
                        column: x => x.RoomId,
                        principalSchema: "cms",
                        principalTable: "ChatRoom",
                        principalColumn: "ChatRoomId");
                    table.ForeignKey(
                        name: "FK_ChatRoomUser_User_ChatUserId",
                        column: x => x.ChatUserId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChatRoom_AppointmentId",
                schema: "cms",
                table: "ChatRoom",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatRoomMessage_FromUserId",
                schema: "cms",
                table: "ChatRoomMessage",
                column: "FromUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatRoomMessage_RoomId",
                schema: "cms",
                table: "ChatRoomMessage",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatRoomUser_ChatUserId",
                schema: "cms",
                table: "ChatRoomUser",
                column: "ChatUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatRoomUser_RoomId",
                schema: "cms",
                table: "ChatRoomUser",
                column: "RoomId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChatRoomMessage",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "ChatRoomUser",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "ChatRoom",
                schema: "cms");

            migrationBuilder.DropColumn(
                name: "ContactPersonEmail",
                schema: "spt",
                table: "SupportTicket");

            migrationBuilder.DropColumn(
                name: "ContactPersonName",
                schema: "spt",
                table: "SupportTicket");

            migrationBuilder.DropColumn(
                name: "ContactPersonPhone",
                schema: "spt",
                table: "SupportTicket");
        }
    }
}
