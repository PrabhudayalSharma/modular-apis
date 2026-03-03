using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class ProgressNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientInsuranceAndSubscriberInfo_OrgInsuredPersonDetails_InsuredPersonDetailsInsuredPersonId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo");

            migrationBuilder.DropForeignKey(
                name: "FK_EmergencyContactNotification_ClientEmergencyContact_ClientEmergencyContactsId",
                schema: "pat",
                table: "EmergencyContactNotification");

            migrationBuilder.DropForeignKey(
                name: "FK_ProgressNoteDiagnosis_Assessment_AssessmentId",
                schema: "prog",
                table: "ProgressNoteDiagnosis");

            migrationBuilder.DropTable(
                name: "ClientEmergencyContact",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "OrgGuardianDetailLogs",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgGuardianDetails",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgInsuredPersonDetails",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgPracticeAssignment",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgReferralSource",
                schema: "org");

            migrationBuilder.DropIndex(
                name: "IX_ProgressNoteDiagnosis_AssessmentId",
                schema: "prog",
                table: "ProgressNoteDiagnosis");

            migrationBuilder.DropIndex(
                name: "IX_EmergencyContactNotification_ClientEmergencyContactsId",
                schema: "pat",
                table: "EmergencyContactNotification");

            migrationBuilder.AddColumn<string>(
                name: "Guid",
                schema: "pat",
                table: "ClientMailingAddress",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VersionId",
                schema: "pat",
                table: "ClientMailingAddress",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Guid",
                schema: "pat",
                table: "ClientContactInfo",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VersionId",
                schema: "pat",
                table: "ClientContactInfo",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Guid",
                schema: "pat",
                table: "ClientAddressContactInfo",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VersionId",
                schema: "pat",
                table: "ClientAddressContactInfo",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GuardianDetailLogs",
                schema: "pat",
                columns: table => new
                {
                    LogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuardianId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MiddleInitail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Suffix = table.Column<int>(type: "int", nullable: true),
                    DOB = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RelationshipId = table.Column<int>(type: "int", nullable: true),
                    Phones = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AptOrUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondaryPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VersionId = table.Column<int>(type: "int", nullable: true),
                    Guid = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_GuardianDetailLogs", x => x.LogId);
                });

            migrationBuilder.CreateTable(
                name: "GuardianDetails",
                schema: "pat",
                columns: table => new
                {
                    GuardianId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MiddleInitail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Suffix = table.Column<int>(type: "int", nullable: true),
                    DOB = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RelationshipId = table.Column<int>(type: "int", nullable: true),
                    Phones = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AptOrUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondaryPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VersionId = table.Column<int>(type: "int", nullable: true),
                    Guid = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_GuardianDetails", x => x.GuardianId);
                    table.ForeignKey(
                        name: "FK_GuardianDetails_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "InsuredPersonDetails",
                schema: "pat",
                columns: table => new
                {
                    InsuredPersonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    InsuredPersonFirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsuredPersonLastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsuredPersonMiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsuredPersonGenderId = table.Column<int>(type: "int", nullable: true),
                    InsuredPersonBirthDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InsuredPersonPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RelationshipId = table.Column<int>(type: "int", nullable: true),
                    InsuredPersonAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsuredPersonApartmentOrUnit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CityName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SuffixId = table.Column<int>(type: "int", nullable: true),
                    ClientInsuranceAndSubscriberInfoId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_InsuredPersonDetails", x => x.InsuredPersonId);
                });

            migrationBuilder.CreateTable(
                name: "PracticeAssignment",
                schema: "pat",
                columns: table => new
                {
                    PracticeAssignmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    PrescribingClinicianId = table.Column<int>(type: "int", nullable: true),
                    TherapistId = table.Column<int>(type: "int", nullable: true),
                    PrimaryLocationId = table.Column<int>(type: "int", nullable: true),
                    PrimaryDiagnosis = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VersionId = table.Column<int>(type: "int", nullable: true),
                    Guid = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_PracticeAssignment", x => x.PracticeAssignmentId);
                    table.ForeignKey(
                        name: "FK_PracticeAssignment_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ReferralSource",
                schema: "pat",
                columns: table => new
                {
                    ReferralId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ReferralSourceId = table.Column<int>(type: "int", nullable: true),
                    ReferralFullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Organization = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReferralPhone = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ReferralEmail = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    VersionId = table.Column<int>(type: "int", nullable: true),
                    Guid = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_ReferralSource", x => x.ReferralId);
                    table.ForeignKey(
                        name: "FK_ReferralSource_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_GuardianDetails_ClientId",
                schema: "pat",
                table: "GuardianDetails",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_PracticeAssignment_ClientId",
                schema: "pat",
                table: "PracticeAssignment",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferralSource_ClientId",
                schema: "pat",
                table: "ReferralSource",
                column: "ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientInsuranceAndSubscriberInfo_InsuredPersonDetails_InsuredPersonDetailsInsuredPersonId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo",
                column: "InsuredPersonDetailsInsuredPersonId",
                principalSchema: "pat",
                principalTable: "InsuredPersonDetails",
                principalColumn: "InsuredPersonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientInsuranceAndSubscriberInfo_InsuredPersonDetails_InsuredPersonDetailsInsuredPersonId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo");

            migrationBuilder.DropTable(
                name: "GuardianDetailLogs",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "GuardianDetails",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "InsuredPersonDetails",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "PracticeAssignment",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "ReferralSource",
                schema: "pat");

            migrationBuilder.DropColumn(
                name: "Guid",
                schema: "pat",
                table: "ClientMailingAddress");

            migrationBuilder.DropColumn(
                name: "VersionId",
                schema: "pat",
                table: "ClientMailingAddress");

            migrationBuilder.DropColumn(
                name: "Guid",
                schema: "pat",
                table: "ClientContactInfo");

            migrationBuilder.DropColumn(
                name: "VersionId",
                schema: "pat",
                table: "ClientContactInfo");

            migrationBuilder.DropColumn(
                name: "Guid",
                schema: "pat",
                table: "ClientAddressContactInfo");

            migrationBuilder.DropColumn(
                name: "VersionId",
                schema: "pat",
                table: "ClientAddressContactInfo");

            migrationBuilder.CreateTable(
                name: "ClientEmergencyContact",
                schema: "pat",
                columns: table => new
                {
                    ClientEmergencyContactsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RelationshipId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientEmergencyContact", x => x.ClientEmergencyContactsId);
                    table.ForeignKey(
                        name: "FK_ClientEmergencyContact_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "OrgGuardianDetailLogs",
                schema: "org",
                columns: table => new
                {
                    LogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AptOrUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DOB = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GuardianId = table.Column<int>(type: "int", nullable: false),
                    Guid = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MiddleInitail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phones = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RelationshipId = table.Column<int>(type: "int", nullable: true),
                    SecondaryPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    Suffix = table.Column<int>(type: "int", nullable: true),
                    VersionId = table.Column<int>(type: "int", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgGuardianDetailLogs", x => x.LogId);
                });

            migrationBuilder.CreateTable(
                name: "OrgGuardianDetails",
                schema: "org",
                columns: table => new
                {
                    GuardianId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AptOrUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DOB = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Guid = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MiddleInitail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phones = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RelationshipId = table.Column<int>(type: "int", nullable: true),
                    SecondaryPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    Suffix = table.Column<int>(type: "int", nullable: true),
                    VersionId = table.Column<int>(type: "int", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgGuardianDetails", x => x.GuardianId);
                    table.ForeignKey(
                        name: "FK_OrgGuardianDetails_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "OrgInsuredPersonDetails",
                schema: "org",
                columns: table => new
                {
                    InsuredPersonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ClientInsuranceAndSubscriberInfoId = table.Column<int>(type: "int", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InsuredPersonAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsuredPersonApartmentOrUnit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsuredPersonBirthDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InsuredPersonFirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsuredPersonGenderId = table.Column<int>(type: "int", nullable: true),
                    InsuredPersonLastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsuredPersonMiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsuredPersonPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RelationshipId = table.Column<int>(type: "int", nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    SuffixId = table.Column<int>(type: "int", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgInsuredPersonDetails", x => x.InsuredPersonId);
                });

            migrationBuilder.CreateTable(
                name: "OrgPracticeAssignment",
                schema: "org",
                columns: table => new
                {
                    PracticeAssignmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Guid = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PrescribingClinicianId = table.Column<int>(type: "int", nullable: true),
                    PrimaryDiagnosis = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PrimaryLocationId = table.Column<int>(type: "int", nullable: true),
                    TherapistId = table.Column<int>(type: "int", nullable: true),
                    VersionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgPracticeAssignment", x => x.PracticeAssignmentId);
                    table.ForeignKey(
                        name: "FK_OrgPracticeAssignment_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "OrgReferralSource",
                schema: "org",
                columns: table => new
                {
                    ReferralId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    DeletedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Guid = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true),
                    LastModifiedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Organization = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReferralEmail = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ReferralFullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReferralPhone = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ReferralSourceId = table.Column<int>(type: "int", nullable: true),
                    VersionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgReferralSource", x => x.ReferralId);
                    table.ForeignKey(
                        name: "FK_OrgReferralSource_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProgressNoteDiagnosis_AssessmentId",
                schema: "prog",
                table: "ProgressNoteDiagnosis",
                column: "AssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyContactNotification_ClientEmergencyContactsId",
                schema: "pat",
                table: "EmergencyContactNotification",
                column: "ClientEmergencyContactsId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientEmergencyContact_ClientId",
                schema: "pat",
                table: "ClientEmergencyContact",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgGuardianDetails_ClientId",
                schema: "org",
                table: "OrgGuardianDetails",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgPracticeAssignment_ClientId",
                schema: "org",
                table: "OrgPracticeAssignment",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgReferralSource_ClientId",
                schema: "org",
                table: "OrgReferralSource",
                column: "ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientInsuranceAndSubscriberInfo_OrgInsuredPersonDetails_InsuredPersonDetailsInsuredPersonId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo",
                column: "InsuredPersonDetailsInsuredPersonId",
                principalSchema: "org",
                principalTable: "OrgInsuredPersonDetails",
                principalColumn: "InsuredPersonId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmergencyContactNotification_ClientEmergencyContact_ClientEmergencyContactsId",
                schema: "pat",
                table: "EmergencyContactNotification",
                column: "ClientEmergencyContactsId",
                principalSchema: "pat",
                principalTable: "ClientEmergencyContact",
                principalColumn: "ClientEmergencyContactsId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProgressNoteDiagnosis_Assessment_AssessmentId",
                schema: "prog",
                table: "ProgressNoteDiagnosis",
                column: "AssessmentId",
                principalSchema: "prog",
                principalTable: "Assessment",
                principalColumn: "AssessmentId");
        }
    }
}
