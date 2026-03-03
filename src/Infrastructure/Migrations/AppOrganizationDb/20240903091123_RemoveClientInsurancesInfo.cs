using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class RemoveClientInsurancesInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientInsuranceAndSubscriberInfo_ClientInsurancesInfo_ClientInsurancesInfoClientInsurancesInfoId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo");

            migrationBuilder.DropForeignKey(
                name: "FK_ProgressNoteAllergy_Assessment_AssessmentId",
                schema: "prog",
                table: "ProgressNoteAllergy");

            migrationBuilder.DropForeignKey(
                name: "FK_ProgressNoteMedication_Assessment_AssessmentId",
                schema: "prog",
                table: "ProgressNoteMedication");

            migrationBuilder.DropTable(
                name: "ClientInsurancesInfo",
                schema: "pat");

            migrationBuilder.DropIndex(
                name: "IX_ProgressNoteMedication_AssessmentId",
                schema: "prog",
                table: "ProgressNoteMedication");

            migrationBuilder.DropIndex(
                name: "IX_ProgressNoteAllergy_AssessmentId",
                schema: "prog",
                table: "ProgressNoteAllergy");

            migrationBuilder.DropIndex(
                name: "IX_ClientInsuranceAndSubscriberInfo_ClientInsurancesInfoClientInsurancesInfoId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo");

            migrationBuilder.AlterColumn<int>(
                name: "AssessmentId",
                schema: "prog",
                table: "ProgressNoteMedication",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ClientId",
                schema: "prog",
                table: "ProgressNoteMedication",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AssessmentId",
                schema: "prog",
                table: "ProgressNoteDiagnosis",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ClientId",
                schema: "prog",
                table: "ProgressNoteDiagnosis",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AssessmentId",
                schema: "prog",
                table: "ProgressNoteAllergy",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ClientId",
                schema: "prog",
                table: "ProgressNoteAllergy",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClientId",
                schema: "prog",
                table: "ProgressNoteMedication");

            migrationBuilder.DropColumn(
                name: "ClientId",
                schema: "prog",
                table: "ProgressNoteDiagnosis");

            migrationBuilder.DropColumn(
                name: "ClientId",
                schema: "prog",
                table: "ProgressNoteAllergy");

            migrationBuilder.AlterColumn<int>(
                name: "AssessmentId",
                schema: "prog",
                table: "ProgressNoteMedication",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AssessmentId",
                schema: "prog",
                table: "ProgressNoteDiagnosis",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AssessmentId",
                schema: "prog",
                table: "ProgressNoteAllergy",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "ClientInsurancesInfo",
                schema: "pat",
                columns: table => new
                {
                    ClientInsurancesInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientCreditCardInfoId = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientInsurancesInfo", x => x.ClientInsurancesInfoId);
                    table.ForeignKey(
                        name: "FK_ClientInsurancesInfo_ClientCreditCardInfo_ClientCreditCardInfoId",
                        column: x => x.ClientCreditCardInfoId,
                        principalSchema: "pat",
                        principalTable: "ClientCreditCardInfo",
                        principalColumn: "ClientCreditCardInfoId");
                    table.ForeignKey(
                        name: "FK_ClientInsurancesInfo_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProgressNoteMedication_AssessmentId",
                schema: "prog",
                table: "ProgressNoteMedication",
                column: "AssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProgressNoteAllergy_AssessmentId",
                schema: "prog",
                table: "ProgressNoteAllergy",
                column: "AssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientInsuranceAndSubscriberInfo_ClientInsurancesInfoClientInsurancesInfoId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo",
                column: "ClientInsurancesInfoClientInsurancesInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientInsurancesInfo_ClientCreditCardInfoId",
                schema: "pat",
                table: "ClientInsurancesInfo",
                column: "ClientCreditCardInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientInsurancesInfo_ClientId",
                schema: "pat",
                table: "ClientInsurancesInfo",
                column: "ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientInsuranceAndSubscriberInfo_ClientInsurancesInfo_ClientInsurancesInfoClientInsurancesInfoId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo",
                column: "ClientInsurancesInfoClientInsurancesInfoId",
                principalSchema: "pat",
                principalTable: "ClientInsurancesInfo",
                principalColumn: "ClientInsurancesInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProgressNoteAllergy_Assessment_AssessmentId",
                schema: "prog",
                table: "ProgressNoteAllergy",
                column: "AssessmentId",
                principalSchema: "prog",
                principalTable: "Assessment",
                principalColumn: "AssessmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProgressNoteMedication_Assessment_AssessmentId",
                schema: "prog",
                table: "ProgressNoteMedication",
                column: "AssessmentId",
                principalSchema: "prog",
                principalTable: "Assessment",
                principalColumn: "AssessmentId");
        }
    }
}
