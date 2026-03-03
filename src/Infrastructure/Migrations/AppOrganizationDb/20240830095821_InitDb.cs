using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Infrastructure.Migrations.AppOrganizationDb
{
    /// <inheritdoc />
    public partial class InitDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "pay");

            migrationBuilder.EnsureSchema(
                name: "pat");

            migrationBuilder.EnsureSchema(
                name: "clm");

            migrationBuilder.EnsureSchema(
                name: "org");

            migrationBuilder.EnsureSchema(
                name: "prog");

            migrationBuilder.EnsureSchema(
                name: "cms");

            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.EnsureSchema(
                name: "mst");

            migrationBuilder.EnsureSchema(
                name: "spt");

            migrationBuilder.CreateTable(
                name: "AdjustmentsForClaim",
                schema: "clm",
                columns: table => new
                {
                    AdjustmentsForClaimId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdjustmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AddjustmentReasonId = table.Column<int>(type: "int", nullable: false),
                    AdjustmentTypeId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimServiceLineId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_AdjustmentsForClaim", x => x.AdjustmentsForClaimId);
                });

            migrationBuilder.CreateTable(
                name: "AppointmentTypeInfo",
                schema: "org",
                columns: table => new
                {
                    AppointmentTypeInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppointmentTypeId = table.Column<int>(type: "int", nullable: true),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    Fees = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ModifierId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_AppointmentTypeInfo", x => x.AppointmentTypeInfoId);
                });

            migrationBuilder.CreateTable(
                name: "AttendeeDetails",
                schema: "cms",
                columns: table => new
                {
                    AttendeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttendeeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MeetingName = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    AttendeeUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_AttendeeDetails", x => x.AttendeeId);
                });

            migrationBuilder.CreateTable(
                name: "AuditlogInfo",
                schema: "org",
                columns: table => new
                {
                    AuditLogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    Screen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AccessToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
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
                    table.PrimaryKey("PK_AuditlogInfo", x => x.AuditLogId);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                schema: "org",
                columns: table => new
                {
                    AuditLogsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OldValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    AuditLogColumnId = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    userType = table.Column<int>(type: "int", nullable: true),
                    ScreenName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EncryptionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccessedToDelete = table.Column<bool>(type: "bit", nullable: true),
                    ParentInfo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IPAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OrganizationID = table.Column<int>(type: "int", nullable: true),
                    LoginAttempt = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OrganizationsOrganizationId = table.Column<int>(type: "int", nullable: true),
                    TablePkId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_AuditLogs", x => x.AuditLogsId);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogTable",
                schema: "org",
                columns: table => new
                {
                    AuditLogTableId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OrganizationID = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_AuditLogTable", x => x.AuditLogTableId);
                });

            migrationBuilder.CreateTable(
                name: "CalendarTrackRecords",
                schema: "org",
                columns: table => new
                {
                    CalendarTrackRecordsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserTypeId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    AppointmentTypeId = table.Column<int>(type: "int", nullable: false),
                    CurrentWorkingDate = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CalendarViewType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    SlotViewId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_CalendarTrackRecords", x => x.CalendarTrackRecordsId);
                });

            migrationBuilder.CreateTable(
                name: "ClaimResponse",
                schema: "clm",
                columns: table => new
                {
                    ClaimResponseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    last_responseid = table.Column<int>(type: "int", nullable: false),
                    status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    claimmd_id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    claimid = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    remote_claimid = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    response_time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    batchid = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sender_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    fileid = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ins_number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    bill_taxid = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    bill_npi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    fdos = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    filename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    senderid = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sender_icn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pcn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    total_charge = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    payerid = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_ClaimResponse", x => x.ClaimResponseId);
                });

            migrationBuilder.CreateTable(
                name: "ClaimResponseMessage",
                schema: "clm",
                columns: table => new
                {
                    ClaimResponseMessageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    claimmd_id = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    responseid = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    fields = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    status = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    mesgid = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    message = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    response_time = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_ClaimResponseMessage", x => x.ClaimResponseMessageId);
                });

            migrationBuilder.CreateTable(
                name: "ClearingHouse",
                schema: "clm",
                columns: table => new
                {
                    ClearingHouseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClearingHouseName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SenderID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReceiverID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InterchangeQualifier = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FTPURL = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    FTPUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FTPPassword = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Path837 = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Path835 = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Path276 = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Path277 = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Path271 = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    OrganizationID = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_ClearingHouse", x => x.ClearingHouseId);
                });

            migrationBuilder.CreateTable(
                name: "ClientCardInfo",
                schema: "pat",
                columns: table => new
                {
                    CardId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    CardName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ExpDate = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ChargeBal = table.Column<bool>(type: "bit", nullable: false),
                    CardCVV = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_ClientCardInfo", x => x.CardId);
                });

            migrationBuilder.CreateTable(
                name: "ClientCreditCardInfo",
                schema: "pat",
                columns: table => new
                {
                    ClientCreditCardInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    TypeOfCardId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CVV = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConsentToChargeBalanceOnFile = table.Column<bool>(type: "bit", nullable: true),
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
                    table.PrimaryKey("PK_ClientCreditCardInfo", x => x.ClientCreditCardInfoId);
                });

            migrationBuilder.CreateTable(
                name: "ClientInfo",
                schema: "pat",
                columns: table => new
                {
                    ClientId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MRN = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreferredName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DOB = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MiddleInitail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Suffix = table.Column<int>(type: "int", nullable: true),
                    GenderAssignedId = table.Column<int>(type: "int", nullable: true),
                    SSN = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaritalStatusId = table.Column<int>(type: "int", nullable: true),
                    RaceId = table.Column<int>(type: "int", nullable: true),
                    EthinicityId = table.Column<int>(type: "int", nullable: true),
                    IsSignatureOnFile = table.Column<bool>(type: "bit", nullable: false),
                    IsNoticesOnFile = table.Column<bool>(type: "bit", nullable: false),
                    HasPortalAccess = table.Column<bool>(type: "bit", nullable: false),
                    FormerNames = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PronounsId = table.Column<int>(type: "int", nullable: true),
                    EmailId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsLock = table.Column<bool>(type: "bit", nullable: false),
                    FinancialSignatureData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GenderExpressionId = table.Column<int>(type: "int", nullable: true),
                    SelfPay = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VersionId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ClientInfo", x => x.ClientId);
                });

            migrationBuilder.CreateTable(
                name: "ClientInfoLog",
                schema: "pat",
                columns: table => new
                {
                    LogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MRN = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PreferredName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DOB = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MiddleInitail = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Suffix = table.Column<int>(type: "int", nullable: true),
                    GenderAssignedId = table.Column<int>(type: "int", nullable: true),
                    SSN = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MaritalStatusId = table.Column<int>(type: "int", nullable: true),
                    RaceId = table.Column<int>(type: "int", nullable: true),
                    EthinicityId = table.Column<int>(type: "int", nullable: true),
                    IsSignatureOnFile = table.Column<bool>(type: "bit", nullable: false),
                    IsNoticesOnFile = table.Column<bool>(type: "bit", nullable: false),
                    HasPortalAccess = table.Column<bool>(type: "bit", nullable: false),
                    FormerNames = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    PronounsId = table.Column<int>(type: "int", nullable: true),
                    EmailId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsLock = table.Column<bool>(type: "bit", nullable: false),
                    FinancialSignatureData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GenderExpressionId = table.Column<int>(type: "int", nullable: true),
                    SelfPay = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VersionId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ClientInfoLog", x => x.LogId);
                });

            migrationBuilder.CreateTable(
                name: "EligibilityCheck",
                schema: "clm",
                columns: table => new
                {
                    EligibilityCheckId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false),
                    ins_addr_1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ins_state = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ins_name_l = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    plan_number = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    group_number = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    plan_begin_date = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ins_zip = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ins_dob = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ins_number = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    elig_result_time = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ins_name_f = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ins_sex = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ins_city = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    eligid = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    elig_result_date = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_EligibilityCheck", x => x.EligibilityCheckId);
                });

            migrationBuilder.CreateTable(
                name: "ERAResponse",
                schema: "dbo",
                columns: table => new
                {
                    ERAResponseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    last_eraid = table.Column<int>(type: "int", nullable: true),
                    check_number = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    payer_companyid = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    paid_amount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    payment_format = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    payerid = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    prov_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    eraid = table.Column<int>(type: "int", nullable: true),
                    prov_account = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    payment_method = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    paid_date = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    payer_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pcn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    claim_received_date = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    total_paid = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalCharge = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ERAResponse", x => x.ERAResponseId);
                });

            migrationBuilder.CreateTable(
                name: "ErrorLogs",
                schema: "dbo",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    status_code = table.Column<int>(type: "int", nullable: false),
                    error_description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    inner_exception = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    source = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    stack_trace = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    error_time = table.Column<DateTime>(type: "datetime2", nullable: true),
                    active = table.Column<bool>(type: "bit", nullable: true),
                    created_datetime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    created_by = table.Column<int>(type: "int", nullable: false),
                    modified_datetime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    modified_by = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ErrorLogs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "FieldSetup",
                schema: "prog",
                columns: table => new
                {
                    FieldSetupId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DataType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_FieldSetup", x => x.FieldSetupId);
                });

            migrationBuilder.CreateTable(
                name: "FormSections",
                schema: "prog",
                columns: table => new
                {
                    FormSectionsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentSectionID = table.Column<int>(type: "int", nullable: true),
                    SectionCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SectionName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SectionField = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_FormSections", x => x.FormSectionsId);
                });

            migrationBuilder.CreateTable(
                name: "InsuranceCompanies",
                schema: "clm",
                columns: table => new
                {
                    InsuranceCompanyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsuranceType = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    State = table.Column<int>(type: "int", nullable: true),
                    Country = table.Column<int>(type: "int", nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Zip = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CarrierPayerID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DayClubByProvider = table.Column<bool>(type: "bit", nullable: false),
                    TPLCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsOthers = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    IsEDIPayer = table.Column<bool>(type: "bit", nullable: false),
                    IsPractitionerIsRenderingProvider = table.Column<bool>(type: "bit", nullable: false),
                    Form1500PrintFormat = table.Column<int>(type: "int", nullable: true),
                    AdditionalClaimInfo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: true),
                    Longitude = table.Column<double>(type: "float", nullable: true),
                    ApartmentNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AcceptAssignment = table.Column<bool>(type: "bit", nullable: false),
                    DisplayInPatientPortal = table.Column<bool>(type: "bit", nullable: false),
                    TaxId = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_InsuranceCompanies", x => x.InsuranceCompanyId);
                });

            migrationBuilder.CreateTable(
                name: "InterventionFields",
                schema: "prog",
                columns: table => new
                {
                    InterventionFieldId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FieldCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_InterventionFields", x => x.InterventionFieldId);
                });

            migrationBuilder.CreateTable(
                name: "Interventions",
                schema: "prog",
                columns: table => new
                {
                    InterventionsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    InterventionData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NarrativeSummary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_Interventions", x => x.InterventionsId);
                });

            migrationBuilder.CreateTable(
                name: "LoginInfo",
                schema: "org",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoginUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LoginUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LoginUserIP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LoginTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LoginStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LoginAccessFailedCount = table.Column<int>(type: "int", nullable: false),
                    IsUserLocked = table.Column<bool>(type: "bit", nullable: false),
                    DeviceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogoutTime = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_LoginInfo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Macro",
                schema: "org",
                columns: table => new
                {
                    MacroId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MacroName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MacroDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_Macro", x => x.MacroId);
                });

            migrationBuilder.CreateTable(
                name: "MasterActionPermission",
                schema: "mst",
                columns: table => new
                {
                    ActionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModuleId = table.Column<int>(type: "int", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ScreenId = table.Column<int>(type: "int", nullable: true),
                    ActionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_MasterActionPermission", x => x.ActionId);
                });

            migrationBuilder.CreateTable(
                name: "MasterAdjustmentGroupCode",
                schema: "mst",
                columns: table => new
                {
                    MasterAdjustmentGroupCodeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReasonCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CodeDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_MasterAdjustmentGroupCode", x => x.MasterAdjustmentGroupCodeId);
                });

            migrationBuilder.CreateTable(
                name: "MasterAppointmentType",
                schema: "mst",
                columns: table => new
                {
                    AppointmentTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppointmentTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterAppointmentType", x => x.AppointmentTypeId);
                });

            migrationBuilder.CreateTable(
                name: "MasterCardType",
                schema: "mst",
                columns: table => new
                {
                    CardTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CardTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterCardType", x => x.CardTypeId);
                });

            migrationBuilder.CreateTable(
                name: "MasterClaimStatus",
                schema: "mst",
                columns: table => new
                {
                    MasterClaimStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterClaimStatus", x => x.MasterClaimStatusId);
                });

            migrationBuilder.CreateTable(
                name: "MasterColors",
                schema: "mst",
                columns: table => new
                {
                    ColorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ColorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterColors", x => x.ColorId);
                });

            migrationBuilder.CreateTable(
                name: "MasterCountries",
                schema: "mst",
                columns: table => new
                {
                    CountryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_MasterCountries", x => x.CountryID);
                });

            migrationBuilder.CreateTable(
                name: "MasterDegree",
                schema: "mst",
                columns: table => new
                {
                    MasterDegreeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DegreeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_MasterDegree", x => x.MasterDegreeId);
                });

            migrationBuilder.CreateTable(
                name: "MasterDiagnosisCode",
                schema: "mst",
                columns: table => new
                {
                    DiagnosisCodeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DiagnosisCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterDiagnosisCode", x => x.DiagnosisCodeId);
                });

            migrationBuilder.CreateTable(
                name: "MasterDiagnosisDisease",
                schema: "prog",
                columns: table => new
                {
                    DiagnosisDiseaseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DiagnosisDiseaseName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterDiagnosisDisease", x => x.DiagnosisDiseaseId);
                });

            migrationBuilder.CreateTable(
                name: "MasterDiagnosisPlan",
                schema: "prog",
                columns: table => new
                {
                    DiagnosisPlanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DiagnosisPlanName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterDiagnosisPlan", x => x.DiagnosisPlanId);
                });

            migrationBuilder.CreateTable(
                name: "MasterDiagnosisStatus",
                schema: "prog",
                columns: table => new
                {
                    DiagnosisStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DiagnosisStatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterDiagnosisStatus", x => x.DiagnosisStatusId);
                });

            migrationBuilder.CreateTable(
                name: "MasterDocumentType",
                schema: "mst",
                columns: table => new
                {
                    DocumentTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterDocumentType", x => x.DocumentTypeID);
                });

            migrationBuilder.CreateTable(
                name: "MasterEthinicity",
                schema: "mst",
                columns: table => new
                {
                    EthinicityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EthinicityName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterEthinicity", x => x.EthinicityId);
                });

            migrationBuilder.CreateTable(
                name: "MasterGender",
                schema: "mst",
                columns: table => new
                {
                    GenderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GenderName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_MasterGender", x => x.GenderId);
                });

            migrationBuilder.CreateTable(
                name: "MasterGenderExpression",
                schema: "mst",
                columns: table => new
                {
                    GenderExpressionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GenderExpressionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_MasterGenderExpression", x => x.GenderExpressionId);
                });

            migrationBuilder.CreateTable(
                name: "MasterICDCode",
                schema: "mst",
                columns: table => new
                {
                    ICDCodeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ICDCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ICDCodeDesc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_MasterICDCode", x => x.ICDCodeId);
                });

            migrationBuilder.CreateTable(
                name: "MasterIllnessAndSymptoms",
                schema: "prog",
                columns: table => new
                {
                    IllnessAndSymptomsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IllnessType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Symptoms = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_MasterIllnessAndSymptoms", x => x.IllnessAndSymptomsId);
                });

            migrationBuilder.CreateTable(
                name: "MasterLabsTestType",
                schema: "prog",
                columns: table => new
                {
                    TestTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterLabsTestType", x => x.TestTypeId);
                });

            migrationBuilder.CreateTable(
                name: "MasterLanguage",
                schema: "mst",
                columns: table => new
                {
                    LanguageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LanguageName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_MasterLanguage", x => x.LanguageId);
                });

            migrationBuilder.CreateTable(
                name: "MasterLateCancellationPlan",
                schema: "prog",
                columns: table => new
                {
                    PlanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlanName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterLateCancellationPlan", x => x.PlanId);
                });

            migrationBuilder.CreateTable(
                name: "MasterLocations",
                schema: "mst",
                columns: table => new
                {
                    LocationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_MasterLocations", x => x.LocationID);
                });

            migrationBuilder.CreateTable(
                name: "MasterMaritalStatus",
                schema: "mst",
                columns: table => new
                {
                    MaritalStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaritalStatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterMaritalStatus", x => x.MaritalStatusId);
                });

            migrationBuilder.CreateTable(
                name: "MasterModality",
                schema: "prog",
                columns: table => new
                {
                    MasterModalityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterModality", x => x.MasterModalityId);
                });

            migrationBuilder.CreateTable(
                name: "MasterModifiers",
                schema: "mst",
                columns: table => new
                {
                    ModifierId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModifierName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterModifiers", x => x.ModifierId);
                });

            migrationBuilder.CreateTable(
                name: "MasterModuleType",
                schema: "mst",
                columns: table => new
                {
                    ModuleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModuleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    ModuleIcon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NavigationLink = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    isMenu = table.Column<bool>(type: "bit", nullable: true),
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
                    table.PrimaryKey("PK_MasterModuleType", x => x.ModuleId);
                });

            migrationBuilder.CreateTable(
                name: "MasterPaymentTypes",
                schema: "mst",
                columns: table => new
                {
                    MasterPaymentTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    AssociatedEntity = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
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
                    table.PrimaryKey("PK_MasterPaymentTypes", x => x.MasterPaymentTypeId);
                });

            migrationBuilder.CreateTable(
                name: "MasterPayRollgroups",
                schema: "mst",
                columns: table => new
                {
                    PayRollGroupID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PayRollGroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterPayRollgroups", x => x.PayRollGroupID);
                });

            migrationBuilder.CreateTable(
                name: "MasterPlaceOfService",
                schema: "mst",
                columns: table => new
                {
                    PlaceOfServiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlaceOfServiceName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    PlaceOfServiceCode = table.Column<int>(type: "int", nullable: true),
                    PlaceCode = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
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
                    table.PrimaryKey("PK_MasterPlaceOfService", x => x.PlaceOfServiceId);
                });

            migrationBuilder.CreateTable(
                name: "MasterPrescribeClinician",
                schema: "mst",
                columns: table => new
                {
                    PrescribeClinicionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrescribeClinicionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterPrescribeClinician", x => x.PrescribeClinicionID);
                });

            migrationBuilder.CreateTable(
                name: "MasterPronouns",
                schema: "mst",
                columns: table => new
                {
                    PronounsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PronounsName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_MasterPronouns", x => x.PronounsId);
                });

            migrationBuilder.CreateTable(
                name: "MasterPsychotherapy",
                schema: "prog",
                columns: table => new
                {
                    MasterPsychotherapyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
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
                    table.PrimaryKey("PK_MasterPsychotherapy", x => x.MasterPsychotherapyId);
                });

            migrationBuilder.CreateTable(
                name: "MasterRace",
                schema: "mst",
                columns: table => new
                {
                    RaceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaceName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterRace", x => x.RaceId);
                });

            migrationBuilder.CreateTable(
                name: "MasterRecurringSchedule",
                schema: "mst",
                columns: table => new
                {
                    RecurringScheduleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecurringScheduleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_MasterRecurringSchedule", x => x.RecurringScheduleId);
                });

            migrationBuilder.CreateTable(
                name: "MasterReferalSource",
                schema: "mst",
                columns: table => new
                {
                    ReferalSourceID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferalSourceName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterReferalSource", x => x.ReferalSourceID);
                });

            migrationBuilder.CreateTable(
                name: "MasterRelationship",
                schema: "mst",
                columns: table => new
                {
                    RelationshipID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RelationshipName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RelationshipType = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_MasterRelationship", x => x.RelationshipID);
                });

            migrationBuilder.CreateTable(
                name: "MasterRoles",
                schema: "mst",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TypeId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_MasterRoles", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "MasterScreeningToolQuestions",
                schema: "org",
                columns: table => new
                {
                    ScreeningToolQuestionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    Question = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_MasterScreeningToolQuestions", x => x.ScreeningToolQuestionId);
                });

            migrationBuilder.CreateTable(
                name: "MasterScreeningType",
                schema: "mst",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    type_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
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
                    table.PrimaryKey("PK_MasterScreeningType", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "MasterScreenPermission",
                schema: "mst",
                columns: table => new
                {
                    ScreenId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModuleId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ScreenName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ScreenIcon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    NavigationLink = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterScreenPermission", x => x.ScreenId);
                });

            migrationBuilder.CreateTable(
                name: "MasterServices",
                schema: "mst",
                columns: table => new
                {
                    ServiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_MasterServices", x => x.ServiceId);
                });

            migrationBuilder.CreateTable(
                name: "MasterSpecialitys",
                schema: "mst",
                columns: table => new
                {
                    SpecialityID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SpecialityName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_MasterSpecialitys", x => x.SpecialityID);
                });

            migrationBuilder.CreateTable(
                name: "MasterSuffix",
                schema: "mst",
                columns: table => new
                {
                    SuffixId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SuffixName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_MasterSuffix", x => x.SuffixId);
                });

            migrationBuilder.CreateTable(
                name: "MasterTerminationReason",
                schema: "prog",
                columns: table => new
                {
                    TerminationReasonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TerminationReasonName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterTerminationReason", x => x.TerminationReasonId);
                });

            migrationBuilder.CreateTable(
                name: "MasterTimeZone",
                schema: "mst",
                columns: table => new
                {
                    TimeZoneId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    StandardTimeOffset = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DayLightSavingTimeOffset = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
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
                    table.PrimaryKey("PK_MasterTimeZone", x => x.TimeZoneId);
                });

            migrationBuilder.CreateTable(
                name: "MasterWeekDays",
                schema: "mst",
                columns: table => new
                {
                    MasterWeekDaysId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WeekDayName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MasterWeekDays", x => x.MasterWeekDaysId);
                });

            migrationBuilder.CreateTable(
                name: "MentalStatusExamination",
                schema: "prog",
                columns: table => new
                {
                    MentalStatusExaminationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MentalStatusExamination", x => x.MentalStatusExaminationId);
                });

            migrationBuilder.CreateTable(
                name: "Message",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessageDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FromUserID = table.Column<int>(type: "int", nullable: false),
                    FromUserType = table.Column<int>(type: "int", nullable: false),
                    UserType = table.Column<int>(type: "int", nullable: false),
                    IsFavourite = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    ParentMessageId = table.Column<int>(type: "int", nullable: true),
                    MessageID1 = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_Message", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Message_Message_MessageID1",
                        column: x => x.MessageID1,
                        principalSchema: "dbo",
                        principalTable: "Message",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OrgFacilitiesSetupInfo",
                schema: "org",
                columns: table => new
                {
                    OrgFacilitiesSetupId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    PracticeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PracticeType = table.Column<int>(type: "int", nullable: true),
                    TaxId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NPI2 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CLIAnumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Website = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Fax = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SecondaryPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    City = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    State = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StreetAddress1 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StreetAddress2 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ZipCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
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
                    table.PrimaryKey("PK_OrgFacilitiesSetupInfo", x => x.OrgFacilitiesSetupId);
                });

            migrationBuilder.CreateTable(
                name: "OrgFacilitySetupLocations",
                schema: "org",
                columns: table => new
                {
                    OrgFacilitySetupLocationsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrgFacilitiesSetupId = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    StreetAddress2 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    State = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    City = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TimeZone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TimeZoneId = table.Column<int>(type: "int", nullable: true),
                    CliANumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Npi2 = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SecondaryPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TaxId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    PayToCity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    PayToState = table.Column<int>(type: "int", nullable: true),
                    PayToStreetAddress1 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PayToStreetAddress2 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PayToZipCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    StreetAddress1 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Website = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EndTime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StartTime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_OrgFacilitySetupLocations", x => x.OrgFacilitySetupLocationsId);
                });

            migrationBuilder.CreateTable(
                name: "OrgInsuredPersonDetails",
                schema: "org",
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
                    table.PrimaryKey("PK_OrgInsuredPersonDetails", x => x.InsuredPersonId);
                });

            migrationBuilder.CreateTable(
                name: "OrgMemberAvailability",
                schema: "org",
                columns: table => new
                {
                    OrgMemberAvailabilityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrgMemberUserId = table.Column<int>(type: "int", nullable: false),
                    DayId = table.Column<int>(type: "int", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartTime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EndTime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    isAvailable = table.Column<bool>(type: "bit", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    ReasonId = table.Column<int>(type: "int", nullable: true),
                    Duration = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_OrgMemberAvailability", x => x.OrgMemberAvailabilityId);
                });

            migrationBuilder.CreateTable(
                name: "OrgMemberInfo",
                schema: "org",
                columns: table => new
                {
                    OrgMemberId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SuffixId = table.Column<int>(type: "int", nullable: true),
                    DisplayName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TaxIdOrSSN = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsClinicalMember = table.Column<bool>(type: "bit", nullable: false),
                    HasPortalAccess = table.Column<bool>(type: "bit", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SignatureOnFile = table.Column<bool>(type: "bit", nullable: true),
                    InsuranceCompany = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SignatureUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    HasOrgAccess = table.Column<bool>(type: "bit", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    AssignedRoleId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_OrgMemberInfo", x => x.OrgMemberId);
                });

            migrationBuilder.CreateTable(
                name: "OrgMembersDocuments",
                schema: "org",
                columns: table => new
                {
                    OrgMemberDocId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrgMemberUserId = table.Column<int>(type: "int", nullable: false),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: true),
                    DocumentTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DocumentExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DocumentTitle = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DocumentFrontImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_OrgMembersDocuments", x => x.OrgMemberDocId);
                });

            migrationBuilder.CreateTable(
                name: "OrgMembersServices",
                schema: "org",
                columns: table => new
                {
                    OrgMembersServicesId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrgMemberUserId = table.Column<int>(type: "int", nullable: false),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_OrgMembersServices", x => x.OrgMembersServicesId);
                });

            migrationBuilder.CreateTable(
                name: "OrgMembersSpeciality",
                schema: "org",
                columns: table => new
                {
                    OrgMembersSpecialityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrgMemberUserId = table.Column<int>(type: "int", nullable: false),
                    SpecialityID = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_OrgMembersSpeciality", x => x.OrgMembersSpecialityId);
                });

            migrationBuilder.CreateTable(
                name: "OrgMemberUser",
                schema: "org",
                columns: table => new
                {
                    OrgMemberUserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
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
                    table.PrimaryKey("PK_OrgMemberUser", x => x.OrgMemberUserId);
                });

            migrationBuilder.CreateTable(
                name: "OrgThirdPartyConfiguration",
                schema: "org",
                columns: table => new
                {
                    ThirdPartyConfigurationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ThirdPartyKey = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    value = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_OrgThirdPartyConfiguration", x => x.ThirdPartyConfigurationId);
                });

            migrationBuilder.CreateTable(
                name: "PaymentDetails",
                schema: "clm",
                columns: table => new
                {
                    PaymentDetailsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaidDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PayerState = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PayerCompanyId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PayerAddr1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProvRouting = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PayerRouting = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PayerCity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EraId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentFormat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PayerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ProvAccount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PayerAccount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PayerZip = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CheckNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_PaymentDetails", x => x.PaymentDetailsId);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                schema: "org",
                columns: table => new
                {
                    PermissionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ModuleId = table.Column<int>(type: "int", nullable: true),
                    ScreenId = table.Column<int>(type: "int", nullable: true),
                    ActionId = table.Column<int>(type: "int", nullable: true),
                    Permission = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_Permissions", x => x.PermissionId);
                });

            migrationBuilder.CreateTable(
                name: "Procedure",
                schema: "org",
                columns: table => new
                {
                    ProcedureAppointmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcedureId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CPTCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ServiceUnit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Fee = table.Column<int>(type: "int", nullable: true),
                    PlaceOfServiceId = table.Column<int>(type: "int", nullable: true),
                    DefaultApptDurationId = table.Column<int>(type: "int", nullable: true),
                    ColorAssignedId = table.Column<int>(type: "int", nullable: true),
                    BillInsurance = table.Column<bool>(type: "bit", nullable: true),
                    AddOnCharge = table.Column<bool>(type: "bit", nullable: true),
                    AllowableVisit = table.Column<bool>(type: "bit", nullable: true),
                    PatientReminder = table.Column<bool>(type: "bit", nullable: true),
                    DefaultAsNextAppt = table.Column<bool>(type: "bit", nullable: true),
                    TelehealthService = table.Column<bool>(type: "bit", nullable: true),
                    LaboratoryService = table.Column<bool>(type: "bit", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: true),
                    ProgressNoteTypeId = table.Column<int>(type: "int", nullable: true),
                    Modifier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    NewVisitSpecialist = table.Column<bool>(type: "bit", nullable: true),
                    NewVisitTherapist = table.Column<bool>(type: "bit", nullable: true),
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
                    table.PrimaryKey("PK_Procedure", x => x.ProcedureAppointmentId);
                });

            migrationBuilder.CreateTable(
                name: "ProgressNoteAddendum",
                schema: "prog",
                columns: table => new
                {
                    AddendumId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: false),
                    SignatureData = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SignOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SignByName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    usertype = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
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
                    table.PrimaryKey("PK_ProgressNoteAddendum", x => x.AddendumId);
                });

            migrationBuilder.CreateTable(
                name: "RecurringAppointment",
                schema: "org",
                columns: table => new
                {
                    RecurringAppointmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OrgMemberId = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: true),
                    RecurringMessage = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EndOnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Indefinite = table.Column<bool>(type: "bit", nullable: true),
                    IsOneDay = table.Column<bool>(type: "bit", nullable: true),
                    OnTheDay = table.Column<int>(type: "int", nullable: true),
                    OnTheFirst_Second = table.Column<int>(type: "int", nullable: true),
                    OnTheJan_Feb = table.Column<int>(type: "int", nullable: true),
                    OnTheMon_Tue = table.Column<int>(type: "int", nullable: true),
                    RecurringScheduleId = table.Column<int>(type: "int", nullable: false),
                    RepeatEvery = table.Column<int>(type: "int", nullable: true),
                    WeekDayNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    endoccurence = table.Column<int>(type: "int", nullable: true),
                    MaxNoOfAppt = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_RecurringAppointment", x => x.RecurringAppointmentId);
                });

            migrationBuilder.CreateTable(
                name: "ReviewOfSystemsFields",
                schema: "prog",
                columns: table => new
                {
                    ReviewOfSystemsFieldsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_ReviewOfSystemsFields", x => x.ReviewOfSystemsFieldsId);
                });

            migrationBuilder.CreateTable(
                name: "ReviewOfSystemsSection",
                schema: "prog",
                columns: table => new
                {
                    ReviewOfSystemsSectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SectionCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SectionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SectionFields = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_ReviewOfSystemsSection", x => x.ReviewOfSystemsSectionId);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                schema: "org",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CodeKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_Roles", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "SitePreference",
                schema: "org",
                columns: table => new
                {
                    PreferenceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_SitePreference", x => x.PreferenceId);
                });

            migrationBuilder.CreateTable(
                name: "SuicidePreventionFields",
                schema: "prog",
                columns: table => new
                {
                    SuicidePreventionFieldsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Datatype = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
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
                    table.PrimaryKey("PK_SuicidePreventionFields", x => x.SuicidePreventionFieldsId);
                });

            migrationBuilder.CreateTable(
                name: "SuicidePreventionSection",
                schema: "prog",
                columns: table => new
                {
                    SuicidePreventionSectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SectionCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SectionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SectionFields = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_SuicidePreventionSection", x => x.SuicidePreventionSectionId);
                });

            migrationBuilder.CreateTable(
                name: "SupportTicket",
                schema: "spt",
                columns: table => new
                {
                    SupportTicketId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    TicketNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    PriorityId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    TypeId = table.Column<int>(type: "int", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CloseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_SupportTicket", x => x.SupportTicketId);
                });

            migrationBuilder.CreateTable(
                name: "SupportTicketActivity",
                schema: "spt",
                columns: table => new
                {
                    SupportTicketActivityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupportTicketId = table.Column<int>(type: "int", nullable: true),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_SupportTicketActivity", x => x.SupportTicketActivityId);
                });

            migrationBuilder.CreateTable(
                name: "SupportTicketCommentDocument",
                schema: "spt",
                columns: table => new
                {
                    SupportTicketCommentDocumentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupportTicketId = table.Column<int>(type: "int", nullable: true),
                    SupportTicketCommentsId = table.Column<int>(type: "int", nullable: true),
                    DocumentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TicketCommentDocumentUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_SupportTicketCommentDocument", x => x.SupportTicketCommentDocumentId);
                });

            migrationBuilder.CreateTable(
                name: "SupportTicketComments",
                schema: "spt",
                columns: table => new
                {
                    SupportTicketCommentsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupportTicketId = table.Column<int>(type: "int", nullable: true),
                    SuperAdminLoginId = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_SupportTicketComments", x => x.SupportTicketCommentsId);
                });

            migrationBuilder.CreateTable(
                name: "SupportTicketContactPersonDetails",
                schema: "spt",
                columns: table => new
                {
                    SupportTicketContactPersonDetailsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupportTicketId = table.Column<int>(type: "int", nullable: false),
                    ContactPersonName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPersonEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPersonPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_SupportTicketContactPersonDetails", x => x.SupportTicketContactPersonDetailsId);
                });

            migrationBuilder.CreateTable(
                name: "SupportTicketDocument",
                schema: "spt",
                columns: table => new
                {
                    SupportTicketDocumentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupportTicketId = table.Column<int>(type: "int", nullable: true),
                    DocumentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TicketDocumentUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_SupportTicketDocument", x => x.SupportTicketDocumentId);
                });

            migrationBuilder.CreateTable(
                name: "tmptables",
                schema: "dbo",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rolename = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Module = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Screen = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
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
                    table.PrimaryKey("PK_tmptables", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "UpdateHistory",
                schema: "org",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TablePkId = table.Column<int>(type: "int", nullable: true),
                    TableName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ColumnName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OldValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HistBatchId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_UpdateHistory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                schema: "org",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MobileNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: true),
                    UserTimeZone = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    ForgotToken = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OTPtoken = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    OTPexpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Guid = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    IsLoggedin = table.Column<bool>(type: "bit", nullable: true),
                    LastLoggedinTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastLoggedoutTime = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_User", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "UserPasswordHistory",
                schema: "org",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    UserTypeId = table.Column<int>(type: "int", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    LogDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_UserPasswordHistory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogColumn",
                schema: "org",
                columns: table => new
                {
                    AuditLogColumnId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ColumnName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AuditLogTableId = table.Column<int>(type: "int", nullable: false),
                    Query = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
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
                    table.PrimaryKey("PK_AuditLogColumn", x => x.AuditLogColumnId);
                    table.ForeignKey(
                        name: "FK_AuditLogColumn_AuditLogTable_AuditLogTableId",
                        column: x => x.AuditLogTableId,
                        principalSchema: "org",
                        principalTable: "AuditLogTable",
                        principalColumn: "AuditLogTableId");
                });

            migrationBuilder.CreateTable(
                name: "CalenderSelectedProviders",
                schema: "org",
                columns: table => new
                {
                    CalenderSelectedProvidersId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CalendarTrackRecordsId = table.Column<int>(type: "int", nullable: false),
                    ProviderId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_CalenderSelectedProviders", x => x.CalenderSelectedProvidersId);
                    table.ForeignKey(
                        name: "FK_CalenderSelectedProviders_CalendarTrackRecords_CalendarTrackRecordsId",
                        column: x => x.CalendarTrackRecordsId,
                        principalSchema: "org",
                        principalTable: "CalendarTrackRecords",
                        principalColumn: "CalendarTrackRecordsId");
                });

            migrationBuilder.CreateTable(
                name: "BatchClaims",
                schema: "clm",
                columns: table => new
                {
                    BatchClaimId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NoOfClaims = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ClearingHouseId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_BatchClaims", x => x.BatchClaimId);
                    table.ForeignKey(
                        name: "FK_BatchClaims_ClearingHouse_ClearingHouseId",
                        column: x => x.ClearingHouseId,
                        principalSchema: "clm",
                        principalTable: "ClearingHouse",
                        principalColumn: "ClearingHouseId");
                });

            migrationBuilder.CreateTable(
                name: "Assessment",
                schema: "prog",
                columns: table => new
                {
                    AssessmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    DiagnosisNarative = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsknownAllergies = table.Column<bool>(type: "bit", nullable: true),
                    IsPsychotropicMedication = table.Column<bool>(type: "bit", nullable: true),
                    MdNarrativeSummary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_Assessment", x => x.AssessmentId);
                    table.ForeignKey(
                        name: "FK_Assessment_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "CardInfo",
                schema: "pay",
                columns: table => new
                {
                    CardInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    CardId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TokenId = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_CardInfo", x => x.CardInfoId);
                    table.ForeignKey(
                        name: "FK_CardInfo_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ChargeInfo",
                schema: "pay",
                columns: table => new
                {
                    ChargeInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    Amount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProviderId = table.Column<int>(type: "int", nullable: true),
                    AppoinmentId = table.Column<int>(type: "int", nullable: true),
                    ChargeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRefunded = table.Column<bool>(type: "bit", nullable: false),
                    RefundAmount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefundReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefundDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefundType = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ChargeInfo", x => x.ChargeInfoId);
                    table.ForeignKey(
                        name: "FK_ChargeInfo_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ClientAddressContactInfo",
                schema: "pat",
                columns: table => new
                {
                    ClientAddressContactInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    PrimaryAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AptOrUnit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CityName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ClientAddressContactInfo", x => x.ClientAddressContactInfoId);
                    table.ForeignKey(
                        name: "FK_ClientAddressContactInfo_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ClientAppointments",
                schema: "pat",
                columns: table => new
                {
                    AppointmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartTime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LocationID = table.Column<int>(type: "int", nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: true),
                    AppointmentTypeId = table.Column<int>(type: "int", nullable: true),
                    StaffId = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ColorID = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    EndTime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Fees = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    isNonPatient = table.Column<bool>(type: "bit", nullable: true),
                    ChooseRoom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    RecurringAppointmentId = table.Column<int>(type: "int", nullable: true),
                    isRecurring = table.Column<bool>(type: "bit", nullable: true),
                    ServiceUnit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    isSentReminderMail = table.Column<bool>(type: "bit", nullable: false),
                    isSentSMS = table.Column<bool>(type: "bit", nullable: false),
                    isPrimeToBill = table.Column<bool>(type: "bit", nullable: false),
                    isPaynow = table.Column<bool>(type: "bit", nullable: true),
                    ClaimsCPTId = table.Column<int>(type: "int", nullable: true),
                    isCheckIn = table.Column<bool>(type: "bit", nullable: true),
                    CheckInTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckOutTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    isResendLink = table.Column<bool>(type: "bit", nullable: true),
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
                    table.PrimaryKey("PK_ClientAppointments", x => x.AppointmentId);
                    table.ForeignKey(
                        name: "FK_ClientAppointments_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ClientContactInfo",
                schema: "pat",
                columns: table => new
                {
                    ClientContactInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ContactTypeId = table.Column<int>(type: "int", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreferenceId = table.Column<int>(type: "int", nullable: true),
                    PrimaryEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecondaryEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentRemindersId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondaryPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecondaryContactTypeId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ClientContactInfo", x => x.ClientContactInfoId);
                    table.ForeignKey(
                        name: "FK_ClientContactInfo_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ClientDocuments",
                schema: "pat",
                columns: table => new
                {
                    ClientDocId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: true),
                    DocumentExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DocumentTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DocumentFrontImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrgMemberUserId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_ClientDocuments", x => x.ClientDocId);
                    table.ForeignKey(
                        name: "FK_ClientDocuments_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ClientEmergencyContacts",
                schema: "pat",
                columns: table => new
                {
                    ClientEmergencyContactsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RelationshipId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_ClientEmergencyContacts", x => x.ClientEmergencyContactsId);
                    table.ForeignKey(
                        name: "FK_ClientEmergencyContacts_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ClientInsurancesInfo",
                schema: "pat",
                columns: table => new
                {
                    ClientInsurancesInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ClientCreditCardInfoId = table.Column<int>(type: "int", nullable: true),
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

            migrationBuilder.CreateTable(
                name: "ClientMailingAddress",
                schema: "pat",
                columns: table => new
                {
                    ClientMailingAddressId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    MailingAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MailingAptOrUnit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MailingCityName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MailingStateId = table.Column<int>(type: "int", nullable: true),
                    MailingZipCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SameAsPrimaryAddress = table.Column<bool>(type: "bit", nullable: true),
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
                    table.PrimaryKey("PK_ClientMailingAddress", x => x.ClientMailingAddressId);
                    table.ForeignKey(
                        name: "FK_ClientMailingAddress_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ClientTreatmentDocument",
                schema: "pat",
                columns: table => new
                {
                    ClientDocId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    OrgMemberUserId = table.Column<int>(type: "int", nullable: false),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: true),
                    DocumentExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DocumentDescription = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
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
                    table.PrimaryKey("PK_ClientTreatmentDocument", x => x.ClientDocId);
                    table.ForeignKey(
                        name: "FK_ClientTreatmentDocument_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "Consents",
                schema: "pat",
                columns: table => new
                {
                    ConsentsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    GuardianId = table.Column<int>(type: "int", nullable: true),
                    GuardianName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Signature = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FormTypeId = table.Column<int>(type: "int", nullable: false),
                    SignOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    EmergencyContactId = table.Column<int>(type: "int", nullable: true),
                    EmergencyContactAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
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
                    table.PrimaryKey("PK_Consents", x => x.ConsentsId);
                    table.ForeignKey(
                        name: "FK_Consents_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "CustomerInfo",
                schema: "pay",
                columns: table => new
                {
                    CardInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_CustomerInfo", x => x.CardInfoId);
                    table.ForeignKey(
                        name: "FK_CustomerInfo_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "DevelopmentalHistory",
                schema: "pat",
                columns: table => new
                {
                    DevelopmentalHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    BoarnAndRaised = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WhoRaised = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ComplicationAtBirth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MilestoneDelays = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NumberOfSibling = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Birthplace = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgressNoteId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_DevelopmentalHistory", x => x.DevelopmentalHistoryId);
                    table.ForeignKey(
                        name: "FK_DevelopmentalHistory_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "EducationalWorkHistory",
                schema: "pat",
                columns: table => new
                {
                    EducationalWorkHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    HighestEducation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentEmployment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreviousEmployment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MilitaryExperience = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AcademicPerformance = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchoolSocialExperience = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgressNoteId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_EducationalWorkHistory", x => x.EducationalWorkHistoryId);
                    table.ForeignKey(
                        name: "FK_EducationalWorkHistory_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "FamilyPsychiatricHistory",
                schema: "pat",
                columns: table => new
                {
                    FamilyPsychiatricHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    CheckMentalHealthConcerns = table.Column<bool>(type: "bit", nullable: false),
                    DepressionFamilyMember = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepressionComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BipolarFamilyMember = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BipolarComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PosttraumaticFamilyMember = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PosttraumaticComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PanicAttacksFamilyMember = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PanicAttacksComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchizophreniaFamilyMember = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchizophreniaComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubstanceAbuseFamilyMember = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubstanceAbuseComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EatingDisorderFamilyMember = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EatingDisorderComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AutismFamilyMember = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AutismComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SuicideFamilyMember = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SuicideComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherFamilyMember = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherComments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NarrativeSummary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExtendedBiologicalRelatives = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImmediateBiologicalRelatives = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgressNoteId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_FamilyPsychiatricHistory", x => x.FamilyPsychiatricHistoryId);
                    table.ForeignKey(
                        name: "FK_FamilyPsychiatricHistory_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "HistoryOfAbuse",
                schema: "pat",
                columns: table => new
                {
                    HistoryOfAbuseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    PhysicalAbuse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmotionalAbuseWhoRaised = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SexualAbuse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OtherAbuse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgressNoteId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_HistoryOfAbuse", x => x.HistoryOfAbuseId);
                    table.ForeignKey(
                        name: "FK_HistoryOfAbuse_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "HistoryOfPresentIllness",
                schema: "prog",
                columns: table => new
                {
                    HistoryOfPresentIllnessId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    SymptomData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IllnessType = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    HistoryOfPresentIllnessText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PertinentNegatives = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_HistoryOfPresentIllness", x => x.HistoryOfPresentIllnessId);
                    table.ForeignKey(
                        name: "FK_HistoryOfPresentIllness_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "Labs",
                schema: "prog",
                columns: table => new
                {
                    LabsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssessmentId = table.Column<int>(type: "int", nullable: true),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TestTypeId = table.Column<int>(type: "int", nullable: false),
                    LabName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProviderId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    IsOrderedToday = table.Column<bool>(type: "bit", nullable: true),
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
                    table.PrimaryKey("PK_Labs", x => x.LabsId);
                    table.ForeignKey(
                        name: "FK_Labs_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "MedicalHistory",
                schema: "pat",
                columns: table => new
                {
                    MedicalHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    MedicalCondition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PastSurgeries = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CurrentMedication = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MediciationAllergies = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrimaryCareProvider = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsContactThem = table.Column<bool>(type: "bit", nullable: false),
                    PCPPhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Pregnant = table.Column<int>(type: "int", nullable: true),
                    Breastfeeding = table.Column<int>(type: "int", nullable: true),
                    NarrativeSummary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OTCsSupplemets = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OtherTreatingSpecialities = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResolvedDiagnosis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgressNoteId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_MedicalHistory", x => x.MedicalHistoryId);
                    table.ForeignKey(
                        name: "FK_MedicalHistory_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "MentalExamination",
                schema: "prog",
                columns: table => new
                {
                    MentalExaminationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    SectionCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SectionData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WLN = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_MentalExamination", x => x.MentalExaminationId);
                    table.ForeignKey(
                        name: "FK_MentalExamination_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "MiscellaneousNote",
                schema: "prog",
                columns: table => new
                {
                    MiscellaneousNoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    StaffId = table.Column<int>(type: "int", nullable: true),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    Opportunities = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MentalStatusExaminationId = table.Column<int>(type: "int", nullable: true),
                    AssessmentId = table.Column<int>(type: "int", nullable: true),
                    SuicideAndPreventionId = table.Column<int>(type: "int", nullable: true),
                    InformedConcent = table.Column<bool>(type: "bit", nullable: false),
                    ClientAdvisedToCall = table.Column<bool>(type: "bit", nullable: false),
                    ClientAdvisedToAdhere = table.Column<bool>(type: "bit", nullable: false),
                    Signature = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CoSignature = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_MiscellaneousNote", x => x.MiscellaneousNoteId);
                    table.ForeignKey(
                        name: "FK_MiscellaneousNote_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "OrgGuardianDetails",
                schema: "org",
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
                    table.PrimaryKey("PK_OrgGuardianDetails", x => x.GuardianId);
                    table.ForeignKey(
                        name: "FK_OrgGuardianDetails_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "OrgPracticeAssignment",
                schema: "org",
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
                    table.PrimaryKey("PK_OrgReferralSource", x => x.ReferralId);
                    table.ForeignKey(
                        name: "FK_OrgReferralSource_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "OtherSocialHistory",
                schema: "pat",
                columns: table => new
                {
                    OtherSocialHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ReligiousPrefrence = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LegalProblems = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SignificantChange = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OtherPatientInformaion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccessToFirearms = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NarrativeSummary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Hobbies = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgressNoteId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_OtherSocialHistory", x => x.OtherSocialHistoryId);
                    table.ForeignKey(
                        name: "FK_OtherSocialHistory_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "PatientAppointment",
                schema: "pat",
                columns: table => new
                {
                    AppointmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    OrgMemberUserId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    AppointmentTypeId = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatustId = table.Column<int>(type: "int", nullable: false),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsultFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    isInsurance = table.Column<bool>(type: "bit", nullable: false),
                    PaymentType = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_PatientAppointment", x => x.AppointmentId);
                    table.ForeignKey(
                        name: "FK_PatientAppointment_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "PatientEmergencyContact",
                schema: "org",
                columns: table => new
                {
                    PatientEmergencyContactsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RelationshipId = table.Column<int>(type: "int", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_PatientEmergencyContact", x => x.PatientEmergencyContactsId);
                    table.ForeignKey(
                        name: "FK_PatientEmergencyContact_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "PreviousPsychotropicMedicationMaster",
                schema: "pat",
                columns: table => new
                {
                    PreviousPsychotropicMedicationMasterId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    DeniesPsychotropicMedication = table.Column<bool>(type: "bit", nullable: true),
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
                    table.PrimaryKey("PK_PreviousPsychotropicMedicationMaster", x => x.PreviousPsychotropicMedicationMasterId);
                    table.ForeignKey(
                        name: "FK_PreviousPsychotropicMedicationMaster_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "PsychiatricHistory",
                schema: "pat",
                columns: table => new
                {
                    PsychiatricHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ReasonForAppointment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PreviousPsychiatricProvider = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameCurrentTherapist = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsPreviousPsychiatric = table.Column<bool>(type: "bit", nullable: false),
                    ReasonAttemptSuicide = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAttemptSuicide = table.Column<bool>(type: "bit", nullable: false),
                    EatingDisorder = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSelfMutilation = table.Column<bool>(type: "bit", nullable: false),
                    IssuesCuttingSelfMutilation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DatesOfPreviousPsychiatric = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NarrativeSummary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CurrentPsychotropicUse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreviousOutputTreatment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreviousPsychotropicUse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PsychiatricInpatientTreatment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubAbuseInpatientTreatment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgressNoteId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_PsychiatricHistory", x => x.PsychiatricHistoryId);
                    table.ForeignKey(
                        name: "FK_PsychiatricHistory_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "Psychotherapy",
                schema: "prog",
                columns: table => new
                {
                    PsychotherapyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterPsychotherapyId = table.Column<int>(type: "int", nullable: false),
                    MasterModalityId = table.Column<int>(type: "int", nullable: false),
                    Goal = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Focus = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_Psychotherapy", x => x.PsychotherapyId);
                    table.ForeignKey(
                        name: "FK_Psychotherapy_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "RelationShipHistory",
                schema: "pat",
                columns: table => new
                {
                    RelationShipHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    MaterialStatus = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NumberOfChildren = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentLiving = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgressNoteId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_RelationShipHistory", x => x.RelationShipHistoryId);
                    table.ForeignKey(
                        name: "FK_RelationShipHistory_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ReleaseOfInformationInfo",
                schema: "pat",
                columns: table => new
                {
                    ReleaseOfInformationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    ProviderId = table.Column<int>(type: "int", nullable: true),
                    RelationshipId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAuthorize = table.Column<bool>(type: "bit", nullable: true),
                    Purpose = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsHealthInformation = table.Column<bool>(type: "bit", nullable: true),
                    IsRecords = table.Column<bool>(type: "bit", nullable: true),
                    HealthRecords = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDateOfAuthorization = table.Column<bool>(type: "bit", nullable: true),
                    DateOfAuthorization = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsLLCFulfills = table.Column<bool>(type: "bit", nullable: true),
                    IsEventOccurs = table.Column<bool>(type: "bit", nullable: true),
                    Event = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PatientSignature = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WitnessSignature = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsComplete = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ReleaseOfInformationInfo", x => x.ReleaseOfInformationId);
                    table.ForeignKey(
                        name: "FK_ReleaseOfInformationInfo_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ReviewOfSystems",
                schema: "prog",
                columns: table => new
                {
                    ReviewOfSystemsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    SectionCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SectionData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_ReviewOfSystems", x => x.ReviewOfSystemsId);
                    table.ForeignKey(
                        name: "FK_ReviewOfSystems_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ScreeningToolAnswers",
                schema: "org",
                columns: table => new
                {
                    ScreeningToolAnswerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    Answer = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    ScreeningToolId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_ScreeningToolAnswers", x => x.ScreeningToolAnswerId);
                    table.ForeignKey(
                        name: "FK_ScreeningToolAnswers_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ScreeningToolInfo",
                schema: "org",
                columns: table => new
                {
                    ScreeningToolId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: true),
                    AssignedToId = table.Column<int>(type: "int", nullable: false),
                    ProviderId = table.Column<int>(type: "int", nullable: true),
                    Version = table.Column<int>(type: "int", nullable: true),
                    IsComplete = table.Column<bool>(type: "bit", nullable: false),
                    Result = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ScreeningToolInfo", x => x.ScreeningToolId);
                    table.ForeignKey(
                        name: "FK_ScreeningToolInfo_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "SubstanceAbuseHistory",
                schema: "pat",
                columns: table => new
                {
                    SubstanceAbuseHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    AlcoholYearUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AlcoholHighestUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AlcoholCurrentUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TobaccoYearUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TobaccoHighestUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TobaccoCurrentUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpioidsYearUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpioidsHighestUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpioidsCurrentUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BenzodiazepinesYearUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BenzodiazepinesHighestUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BenzodiazepinesCurrentUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CocaineYearUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CocaineHighestUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CocaineCurrentUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MethamphetamineYearUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MethamphetamineHighestUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MethamphetamineCurrentUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MarijuanaYearUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MarijuanaHighestUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MarijuanaCurrentUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NoSubstanceAbuseConcerns = table.Column<bool>(type: "bit", nullable: true),
                    NarrativeSummary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BlackoutsHx = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InfectiousDiseaseHx = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubstanceHx = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgressNoteId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_SubstanceAbuseHistory", x => x.SubstanceAbuseHistoryId);
                    table.ForeignKey(
                        name: "FK_SubstanceAbuseHistory_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "SuicideAndPrevention",
                schema: "prog",
                columns: table => new
                {
                    SuicideAndPreventionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    SectionCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SectionData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_SuicideAndPrevention", x => x.SuicideAndPreventionId);
                    table.ForeignKey(
                        name: "FK_SuicideAndPrevention_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "TreatmentPlan",
                schema: "prog",
                columns: table => new
                {
                    TreatmentPlanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    StaffId = table.Column<int>(type: "int", nullable: true),
                    AppointmentId = table.Column<int>(type: "int", nullable: false),
                    DateInitated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextReview = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateClosed = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReasonClosed = table.Column<int>(type: "int", nullable: true),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Signature = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: false),
                    Months = table.Column<int>(type: "int", nullable: true),
                    CoSignature = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_TreatmentPlan", x => x.TreatmentPlanId);
                    table.ForeignKey(
                        name: "FK_TreatmentPlan_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "Benefits",
                schema: "clm",
                columns: table => new
                {
                    BenefitsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Insurance_type_description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Insurance_type_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Date_of_last_update = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Benefit_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Benefit_coverage_description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Benefit_notes = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Insurance_plan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Benefit_coverage_code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Benefit_description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Benefit_amount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Benefit_level_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Benefit_period_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Inplan_network = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Benefit_level_description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Benefit_period_description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    EligibilityCheckId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_Benefits", x => x.BenefitsId);
                    table.ForeignKey(
                        name: "FK_Benefits_EligibilityCheck_EligibilityCheckId",
                        column: x => x.EligibilityCheckId,
                        principalSchema: "clm",
                        principalTable: "EligibilityCheck",
                        principalColumn: "EligibilityCheckId");
                });

            migrationBuilder.CreateTable(
                name: "MasterState",
                schema: "mst",
                columns: table => new
                {
                    StateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StateName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CountryID = table.Column<int>(type: "int", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    StateShortName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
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
                    table.PrimaryKey("PK_MasterState", x => x.StateId);
                    table.ForeignKey(
                        name: "FK_MasterState_MasterCountries_CountryID",
                        column: x => x.CountryID,
                        principalSchema: "mst",
                        principalTable: "MasterCountries",
                        principalColumn: "CountryID");
                });

            migrationBuilder.CreateTable(
                name: "ExaminationType",
                schema: "prog",
                columns: table => new
                {
                    ExaminationTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MentalStatusExaminationId = table.Column<int>(type: "int", nullable: false),
                    MentalTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_ExaminationType", x => x.ExaminationTypeId);
                    table.ForeignKey(
                        name: "FK_ExaminationType_MentalStatusExamination_MentalStatusExaminationId",
                        column: x => x.MentalStatusExaminationId,
                        principalSchema: "prog",
                        principalTable: "MentalStatusExamination",
                        principalColumn: "MentalStatusExaminationId");
                });

            migrationBuilder.CreateTable(
                name: "MessageDocuments",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessageID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DocUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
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
                    table.PrimaryKey("PK_MessageDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MessageDocuments_Message_MessageID",
                        column: x => x.MessageID,
                        principalSchema: "dbo",
                        principalTable: "Message",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MessageRecepient",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessageDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Unread = table.Column<bool>(type: "bit", nullable: false),
                    MessageId = table.Column<int>(type: "int", nullable: false),
                    ToUserID = table.Column<int>(type: "int", nullable: false),
                    IsFavourite = table.Column<bool>(type: "bit", nullable: false),
                    CreatedByUserType = table.Column<int>(type: "int", nullable: false),
                    ToUserType = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_MessageRecepient", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MessageRecepient_Message_MessageId",
                        column: x => x.MessageId,
                        principalSchema: "dbo",
                        principalTable: "Message",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OrgFacilitySetupPayToAddress",
                schema: "org",
                columns: table => new
                {
                    PayToAddressId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrgFacilitiesSetupId = table.Column<int>(type: "int", nullable: false),
                    StreetAddress2 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ZipCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    State = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    City = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TimeZoneId = table.Column<int>(type: "int", nullable: true),
                    StreetAddress1 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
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
                    table.PrimaryKey("PK_OrgFacilitySetupPayToAddress", x => x.PayToAddressId);
                    table.ForeignKey(
                        name: "FK_OrgFacilitySetupPayToAddress_OrgFacilitiesSetupInfo_OrgFacilitiesSetupId",
                        column: x => x.OrgFacilitiesSetupId,
                        principalSchema: "org",
                        principalTable: "OrgFacilitiesSetupInfo",
                        principalColumn: "OrgFacilitiesSetupId");
                });

            migrationBuilder.CreateTable(
                name: "OrgMemberContactInfo",
                schema: "org",
                columns: table => new
                {
                    OrgMemberContactInfoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrgMemberId = table.Column<int>(type: "int", nullable: false),
                    StreetAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    City = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PersonalEmail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DateOfHire = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Role = table.Column<int>(type: "int", nullable: true),
                    IncidentToSupervisor = table.Column<int>(type: "int", nullable: true),
                    OrgEmail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_OrgMemberContactInfo", x => x.OrgMemberContactInfoID);
                    table.ForeignKey(
                        name: "FK_OrgMemberContactInfo_OrgMemberInfo_OrgMemberId",
                        column: x => x.OrgMemberId,
                        principalSchema: "org",
                        principalTable: "OrgMemberInfo",
                        principalColumn: "OrgMemberId");
                });

            migrationBuilder.CreateTable(
                name: "OrgMemberContactInfoLocation",
                schema: "org",
                columns: table => new
                {
                    LocationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrgMemberId = table.Column<int>(type: "int", nullable: false),
                    Location = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_OrgMemberContactInfoLocation", x => x.LocationId);
                    table.ForeignKey(
                        name: "FK_OrgMemberContactInfoLocation_OrgMemberInfo_OrgMemberId",
                        column: x => x.OrgMemberId,
                        principalSchema: "org",
                        principalTable: "OrgMemberInfo",
                        principalColumn: "OrgMemberId");
                });

            migrationBuilder.CreateTable(
                name: "OrgMemberEducationAndCred",
                schema: "org",
                columns: table => new
                {
                    OrgMemberEducationAndCredId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrgMemberId = table.Column<int>(type: "int", nullable: false),
                    Degree = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Credentials = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CAQHid = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NPI = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StateLicense = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SLExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DEA = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DEAExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CDS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CDSEXpirationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BoardAffiliationName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BoardID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BoardExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BoardAffiliationName2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BoardExpirationDate2 = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BoardID2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SLExpirationDate2 = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StateLicense2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StateLicenseStateId = table.Column<int>(type: "int", nullable: true),
                    StateLicenseStateId2 = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_OrgMemberEducationAndCred", x => x.OrgMemberEducationAndCredId);
                    table.ForeignKey(
                        name: "FK_OrgMemberEducationAndCred_OrgMemberInfo_OrgMemberId",
                        column: x => x.OrgMemberId,
                        principalSchema: "org",
                        principalTable: "OrgMemberInfo",
                        principalColumn: "OrgMemberId");
                });

            migrationBuilder.CreateTable(
                name: "OrgMembersDetails",
                schema: "org",
                columns: table => new
                {
                    OrgMembersDetailsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrgMemberUserId = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CountryId = table.Column<int>(type: "int", nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    CityName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DegreeId = table.Column<int>(type: "int", nullable: true),
                    PractitionerLicenseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NPI = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateOfHire = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GenderId = table.Column<int>(type: "int", nullable: true),
                    CHAQID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PhoneNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TaxId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PayrollGroupId = table.Column<int>(type: "int", nullable: true),
                    AssessmentFromRate = table.Column<double>(type: "float", nullable: true),
                    TreatmentNotesRate = table.Column<double>(type: "float", nullable: true),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsPortalAccess = table.Column<bool>(type: "bit", nullable: false),
                    LaunguageId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_OrgMembersDetails", x => x.OrgMembersDetailsId);
                    table.ForeignKey(
                        name: "FK_OrgMembersDetails_OrgMemberUser_OrgMemberUserId",
                        column: x => x.OrgMemberUserId,
                        principalSchema: "org",
                        principalTable: "OrgMemberUser",
                        principalColumn: "OrgMemberUserId");
                });

            migrationBuilder.CreateTable(
                name: "ERAClaim",
                schema: "clm",
                columns: table => new
                {
                    ERAClaimId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromDos = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ThruDos = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CrossoverCarrier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PayerIcn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CrossoverId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Pcn = table.Column<int>(type: "int", nullable: true),
                    TotalCharge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PaymentId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ERAClaim", x => x.ERAClaimId);
                    table.ForeignKey(
                        name: "FK_ERAClaim_PaymentDetails_PaymentId",
                        column: x => x.PaymentId,
                        principalSchema: "clm",
                        principalTable: "PaymentDetails",
                        principalColumn: "PaymentDetailsId");
                });

            migrationBuilder.CreateTable(
                name: "ChatConnectedUser",
                schema: "cms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConnectionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ChatConnectedUser", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatConnectedUser_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "OpenTokSettings",
                schema: "cms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    APIKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APISecret = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APIUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    User_CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    User_DeletedByUserId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_OpenTokSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OpenTokSettings_User_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_OpenTokSettings_User_User_CreatedByUserId",
                        column: x => x.User_CreatedByUserId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_OpenTokSettings_User_User_DeletedByUserId",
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
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PatientID = table.Column<int>(type: "int", nullable: true),
                    SessionID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StaffId = table.Column<int>(type: "int", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    User_CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    User_DeletedByUserId = table.Column<int>(type: "int", nullable: true),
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
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TelehealthSessionDetailID = table.Column<int>(type: "int", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TokenExpiry = table.Column<double>(type: "float", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsStaffToken = table.Column<bool>(type: "bit", nullable: false),
                    InvitationId = table.Column<int>(type: "int", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    User_CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    User_DeletedByUserId = table.Column<int>(type: "int", nullable: true),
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

            migrationBuilder.CreateTable(
                name: "UsersToRoles",
                schema: "org",
                columns: table => new
                {
                    UserRoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_UsersToRoles", x => x.UserRoleId);
                    table.ForeignKey(
                        name: "FK_UsersToRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "org",
                        principalTable: "Roles",
                        principalColumn: "RoleId");
                    table.ForeignKey(
                        name: "FK_UsersToRoles_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "org",
                        principalTable: "User",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "ProgressNoteAllergy",
                schema: "prog",
                columns: table => new
                {
                    ProgressNoteAllergyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssessmentId = table.Column<int>(type: "int", nullable: false),
                    AllergyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AllergyReactionId = table.Column<int>(type: "int", nullable: false),
                    statusId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_ProgressNoteAllergy", x => x.ProgressNoteAllergyId);
                    table.ForeignKey(
                        name: "FK_ProgressNoteAllergy_Assessment_AssessmentId",
                        column: x => x.AssessmentId,
                        principalSchema: "prog",
                        principalTable: "Assessment",
                        principalColumn: "AssessmentId");
                });

            migrationBuilder.CreateTable(
                name: "ProgressNoteDiagnosis",
                schema: "prog",
                columns: table => new
                {
                    ProgressNoteDiagnosisId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssessmentId = table.Column<int>(type: "int", nullable: false),
                    DiagnosisDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DiagnosisCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Diagnosis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BillingOrder = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: true),
                    Disease = table.Column<int>(type: "int", nullable: true),
                    Plan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProviderId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ProgressNoteDiagnosis", x => x.ProgressNoteDiagnosisId);
                    table.ForeignKey(
                        name: "FK_ProgressNoteDiagnosis_Assessment_AssessmentId",
                        column: x => x.AssessmentId,
                        principalSchema: "prog",
                        principalTable: "Assessment",
                        principalColumn: "AssessmentId");
                });

            migrationBuilder.CreateTable(
                name: "ProgressNoteMedication",
                schema: "prog",
                columns: table => new
                {
                    ProgressNoteMedicationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssessmentId = table.Column<int>(type: "int", nullable: false),
                    MedicineName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MedicineStrength = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Directions = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastOrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Refills = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    PharmacyId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ProgressNoteMedication", x => x.ProgressNoteMedicationId);
                    table.ForeignKey(
                        name: "FK_ProgressNoteMedication_Assessment_AssessmentId",
                        column: x => x.AssessmentId,
                        principalSchema: "prog",
                        principalTable: "Assessment",
                        principalColumn: "AssessmentId");
                });

            migrationBuilder.CreateTable(
                name: "ClaimUploadResponse",
                schema: "clm",
                columns: table => new
                {
                    ClaimUploadResponseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    EncounterId = table.Column<int>(type: "int", nullable: true),
                    ClaimId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClaimMDId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BatchId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BillNpi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BillTaxId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fdos = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fileid = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Filename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayerId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pcn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SenderIcn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SenderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SenderId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalCharge = table.Column<double>(type: "float", nullable: false),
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
                    table.PrimaryKey("PK_ClaimUploadResponse", x => x.ClaimUploadResponseId);
                    table.ForeignKey(
                        name: "FK_ClaimUploadResponse_ClientAppointments_EncounterId",
                        column: x => x.EncounterId,
                        principalSchema: "pat",
                        principalTable: "ClientAppointments",
                        principalColumn: "AppointmentId");
                    table.ForeignKey(
                        name: "FK_ClaimUploadResponse_ClientInfo_PatientId",
                        column: x => x.PatientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "MeetingDetails",
                schema: "cms",
                columns: table => new
                {
                    MeetingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppointmentId = table.Column<int>(type: "int", nullable: false),
                    MeetingName = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    MeetingDuration = table.Column<TimeSpan>(type: "time", nullable: true),
                    MeetingStartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MeetingStatus = table.Column<int>(type: "int", nullable: true),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_MeetingDetails", x => x.MeetingId);
                    table.ForeignKey(
                        name: "FK_MeetingDetails_ClientAppointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalSchema: "pat",
                        principalTable: "ClientAppointments",
                        principalColumn: "AppointmentId");
                });

            migrationBuilder.CreateTable(
                name: "prog",
                schema: "prog",
                columns: table => new
                {
                    ProgressNotesId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProgressNotesTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProgressNotesDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProgressNoteTypeId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    ProviderId = table.Column<int>(type: "int", nullable: true),
                    CPTCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    RecurringAppointmentId = table.Column<int>(type: "int", nullable: true),
                    AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    SignOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevisitId = table.Column<int>(type: "int", nullable: true),
                    CoProviderId = table.Column<int>(type: "int", nullable: true),
                    CoSignOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsCoSign = table.Column<bool>(type: "bit", nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SignByType = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_prog", x => x.ProgressNotesId);
                    table.ForeignKey(
                        name: "FK_prog_ClientAppointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalSchema: "pat",
                        principalTable: "ClientAppointments",
                        principalColumn: "AppointmentId");
                    table.ForeignKey(
                        name: "FK_prog_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_prog_OrgMemberInfo_ProviderId",
                        column: x => x.ProviderId,
                        principalSchema: "org",
                        principalTable: "OrgMemberInfo",
                        principalColumn: "OrgMemberId");
                    table.ForeignKey(
                        name: "FK_prog_RecurringAppointment_RecurringAppointmentId",
                        column: x => x.RecurringAppointmentId,
                        principalSchema: "org",
                        principalTable: "RecurringAppointment",
                        principalColumn: "RecurringAppointmentId");
                });

            migrationBuilder.CreateTable(
                name: "PatientEncounter",
                schema: "clm",
                columns: table => new
                {
                    PatientEncounterId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientID = table.Column<int>(type: "int", nullable: false),
                    PatientAppointmentId = table.Column<int>(type: "int", nullable: false),
                    DateOfService = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StaffID = table.Column<int>(type: "int", nullable: false),
                    NonBillableNotes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsBillableEncounter = table.Column<bool>(type: "bit", nullable: true),
                    OfficeAddressID = table.Column<int>(type: "int", nullable: true),
                    ServiceLocationID = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NotetypeId = table.Column<int>(type: "int", nullable: true),
                    OrganizationID = table.Column<int>(type: "int", nullable: false),
                    CustomAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomAddressID = table.Column<int>(type: "int", nullable: true),
                    AppointmentTypeId = table.Column<int>(type: "int", nullable: false),
                    MasterPatientLocationId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_PatientEncounter", x => x.PatientEncounterId);
                    table.ForeignKey(
                        name: "FK_PatientEncounter_ClientAppointments_PatientAppointmentId",
                        column: x => x.PatientAppointmentId,
                        principalSchema: "pat",
                        principalTable: "ClientAppointments",
                        principalColumn: "AppointmentId");
                    table.ForeignKey(
                        name: "FK_PatientEncounter_ClientContactInfo_OfficeAddressID",
                        column: x => x.OfficeAddressID,
                        principalSchema: "pat",
                        principalTable: "ClientContactInfo",
                        principalColumn: "ClientContactInfoId");
                    table.ForeignKey(
                        name: "FK_PatientEncounter_ClientInfo_PatientID",
                        column: x => x.PatientID,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_PatientEncounter_MasterAppointmentType_AppointmentTypeId",
                        column: x => x.AppointmentTypeId,
                        principalSchema: "mst",
                        principalTable: "MasterAppointmentType",
                        principalColumn: "AppointmentTypeId");
                    table.ForeignKey(
                        name: "FK_PatientEncounter_OrgMemberInfo_StaffID",
                        column: x => x.StaffID,
                        principalSchema: "org",
                        principalTable: "OrgMemberInfo",
                        principalColumn: "OrgMemberId");
                });

            migrationBuilder.CreateTable(
                name: "ClientInsuranceAndSubscriberInfo",
                schema: "pat",
                columns: table => new
                {
                    ClientInsuranceAndSubscriberInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    InsuranceCompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsuranceCompanyAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsuranceIssueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InsuranceGroupName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsurancePlanName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsuranceIdNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrimaryInsuranceNotes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsClientAndInsuredPersonSame = table.Column<bool>(type: "bit", nullable: true),
                    InsuredPersonDetailsInsuredPersonId = table.Column<int>(type: "int", nullable: true),
                    InsuranceFrontImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsuranceBackImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientInsurancesInfoClientInsurancesInfoId = table.Column<int>(type: "int", nullable: true),
                    InsuranceEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InsuranceID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsuranceTypeId = table.Column<int>(type: "int", nullable: false),
                    Coinsurance = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Copay = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Deductible = table.Column<bool>(type: "bit", nullable: false),
                    InsuranceCompanyId = table.Column<int>(type: "int", nullable: false),
                    ShowInsuredPerson = table.Column<bool>(type: "bit", nullable: true),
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
                    table.PrimaryKey("PK_ClientInsuranceAndSubscriberInfo", x => x.ClientInsuranceAndSubscriberInfoId);
                    table.ForeignKey(
                        name: "FK_ClientInsuranceAndSubscriberInfo_ClientInsurancesInfo_ClientInsurancesInfoClientInsurancesInfoId",
                        column: x => x.ClientInsurancesInfoClientInsurancesInfoId,
                        principalSchema: "pat",
                        principalTable: "ClientInsurancesInfo",
                        principalColumn: "ClientInsurancesInfoId");
                    table.ForeignKey(
                        name: "FK_ClientInsuranceAndSubscriberInfo_OrgInsuredPersonDetails_InsuredPersonDetailsInsuredPersonId",
                        column: x => x.InsuredPersonDetailsInsuredPersonId,
                        principalSchema: "org",
                        principalTable: "OrgInsuredPersonDetails",
                        principalColumn: "InsuredPersonId");
                });

            migrationBuilder.CreateTable(
                name: "ClientTreatmentDocumentDetails",
                schema: "pat",
                columns: table => new
                {
                    ClientTreatmentDocDetailsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientTreatmentDocId = table.Column<int>(type: "int", nullable: false),
                    DocumentName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DocumentURL = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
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
                    table.PrimaryKey("PK_ClientTreatmentDocumentDetails", x => x.ClientTreatmentDocDetailsId);
                    table.ForeignKey(
                        name: "FK_ClientTreatmentDocumentDetails_ClientTreatmentDocument_ClientTreatmentDocId",
                        column: x => x.ClientTreatmentDocId,
                        principalSchema: "pat",
                        principalTable: "ClientTreatmentDocument",
                        principalColumn: "ClientDocId");
                });

            migrationBuilder.CreateTable(
                name: "GroupSessionInvitations",
                schema: "cms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InvitaionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    SessionId = table.Column<int>(type: "int", nullable: true),
                    SessionMode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InvitedAppointmentId = table.Column<int>(type: "int", nullable: true),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    User_CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    User_DeletedByUserId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_GroupSessionInvitations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GroupSessionInvitations_PatientAppointment_AppointmentId",
                        column: x => x.AppointmentId,
                        principalSchema: "pat",
                        principalTable: "PatientAppointment",
                        principalColumn: "AppointmentId");
                    table.ForeignKey(
                        name: "FK_GroupSessionInvitations_PatientAppointment_InvitedAppointmentId",
                        column: x => x.InvitedAppointmentId,
                        principalSchema: "pat",
                        principalTable: "PatientAppointment",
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
                name: "PatientAppointmentHistory",
                schema: "pat",
                columns: table => new
                {
                    AppointmentHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    OrgMemberId = table.Column<int>(type: "int", nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: true),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RescheduleCharge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EndTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_PatientAppointmentHistory", x => x.AppointmentHistoryId);
                    table.ForeignKey(
                        name: "FK_PatientAppointmentHistory_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_PatientAppointmentHistory_OrgMemberInfo_OrgMemberId",
                        column: x => x.OrgMemberId,
                        principalSchema: "org",
                        principalTable: "OrgMemberInfo",
                        principalColumn: "OrgMemberId");
                    table.ForeignKey(
                        name: "FK_PatientAppointmentHistory_PatientAppointment_AppointmentId",
                        column: x => x.AppointmentId,
                        principalSchema: "pat",
                        principalTable: "PatientAppointment",
                        principalColumn: "AppointmentId");
                });

            migrationBuilder.CreateTable(
                name: "EmargencyContactNotification",
                schema: "org",
                columns: table => new
                {
                    EmargencyContactNotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientEmergencyContactsId = table.Column<int>(type: "int", nullable: false),
                    EmailNotification = table.Column<bool>(type: "bit", nullable: false),
                    TextNotification = table.Column<bool>(type: "bit", nullable: false),
                    VoiceCallNotification = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_EmargencyContactNotification", x => x.EmargencyContactNotificationId);
                    table.ForeignKey(
                        name: "FK_EmargencyContactNotification_PatientEmergencyContact_PatientEmergencyContactsId",
                        column: x => x.PatientEmergencyContactsId,
                        principalSchema: "org",
                        principalTable: "PatientEmergencyContact",
                        principalColumn: "PatientEmergencyContactsId");
                });

            migrationBuilder.CreateTable(
                name: "ADHDOrPsychostimulants",
                schema: "pat",
                columns: table => new
                {
                    ADHDOrPsychostimulantsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PreviousPsychotropicMedicationMasterId = table.Column<int>(type: "int", nullable: false),
                    Adderall = table.Column<bool>(type: "bit", nullable: false),
                    ConcertaOrMetadate = table.Column<bool>(type: "bit", nullable: false),
                    Dexedrine = table.Column<bool>(type: "bit", nullable: false),
                    Focalin = table.Column<bool>(type: "bit", nullable: false),
                    IntunivOrTenex = table.Column<bool>(type: "bit", nullable: false),
                    Nuvigil = table.Column<bool>(type: "bit", nullable: false),
                    Provigil = table.Column<bool>(type: "bit", nullable: false),
                    Qelbree = table.Column<bool>(type: "bit", nullable: false),
                    Ritalin = table.Column<bool>(type: "bit", nullable: false),
                    Strattera = table.Column<bool>(type: "bit", nullable: false),
                    Vyvanse = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_ADHDOrPsychostimulants", x => x.ADHDOrPsychostimulantsId);
                    table.ForeignKey(
                        name: "FK_ADHDOrPsychostimulants_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId",
                        column: x => x.PreviousPsychotropicMedicationMasterId,
                        principalSchema: "pat",
                        principalTable: "PreviousPsychotropicMedicationMaster",
                        principalColumn: "PreviousPsychotropicMedicationMasterId");
                });

            migrationBuilder.CreateTable(
                name: "CognitiveEnhancers",
                schema: "pat",
                columns: table => new
                {
                    CognitiveEnhancersId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PreviousPsychotropicMedicationMasterId = table.Column<int>(type: "int", nullable: false),
                    Aricept = table.Column<bool>(type: "bit", nullable: false),
                    Axona = table.Column<bool>(type: "bit", nullable: false),
                    Exelon = table.Column<bool>(type: "bit", nullable: false),
                    Namenda = table.Column<bool>(type: "bit", nullable: false),
                    Razadyne = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_CognitiveEnhancers", x => x.CognitiveEnhancersId);
                    table.ForeignKey(
                        name: "FK_CognitiveEnhancers_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId",
                        column: x => x.PreviousPsychotropicMedicationMasterId,
                        principalSchema: "pat",
                        principalTable: "PreviousPsychotropicMedicationMaster",
                        principalColumn: "PreviousPsychotropicMedicationMasterId");
                });

            migrationBuilder.CreateTable(
                name: "CommonAntidepressants",
                schema: "pat",
                columns: table => new
                {
                    CommonAntidepressantsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PreviousPsychotropicMedicationMasterId = table.Column<int>(type: "int", nullable: false),
                    Celexa = table.Column<bool>(type: "bit", nullable: false),
                    Cymbalta = table.Column<bool>(type: "bit", nullable: false),
                    Effexor = table.Column<bool>(type: "bit", nullable: false),
                    Fetzima = table.Column<bool>(type: "bit", nullable: false),
                    Lexapro = table.Column<bool>(type: "bit", nullable: false),
                    Luvox = table.Column<bool>(type: "bit", nullable: false),
                    Paxil = table.Column<bool>(type: "bit", nullable: false),
                    Pristiq = table.Column<bool>(type: "bit", nullable: false),
                    Prozac = table.Column<bool>(type: "bit", nullable: false),
                    Remeron = table.Column<bool>(type: "bit", nullable: false),
                    Serzone = table.Column<bool>(type: "bit", nullable: false),
                    Trintellix = table.Column<bool>(type: "bit", nullable: false),
                    Viibryd = table.Column<bool>(type: "bit", nullable: false),
                    Wellbutrin = table.Column<bool>(type: "bit", nullable: false),
                    Zoloft = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_CommonAntidepressants", x => x.CommonAntidepressantsId);
                    table.ForeignKey(
                        name: "FK_CommonAntidepressants_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId",
                        column: x => x.PreviousPsychotropicMedicationMasterId,
                        principalSchema: "pat",
                        principalTable: "PreviousPsychotropicMedicationMaster",
                        principalColumn: "PreviousPsychotropicMedicationMasterId");
                });

            migrationBuilder.CreateTable(
                name: "LessCommonAntidepressants",
                schema: "pat",
                columns: table => new
                {
                    LessCommonAntidepressantsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PreviousPsychotropicMedicationMasterId = table.Column<int>(type: "int", nullable: false),
                    Anafranil = table.Column<bool>(type: "bit", nullable: false),
                    Elavil = table.Column<bool>(type: "bit", nullable: false),
                    Emsam = table.Column<bool>(type: "bit", nullable: false),
                    Ludiomil = table.Column<bool>(type: "bit", nullable: false),
                    Marpan = table.Column<bool>(type: "bit", nullable: false),
                    Nardi = table.Column<bool>(type: "bit", nullable: false),
                    Norpramin = table.Column<bool>(type: "bit", nullable: false),
                    Pamelor = table.Column<bool>(type: "bit", nullable: false),
                    Parnate = table.Column<bool>(type: "bit", nullable: false),
                    Spravato = table.Column<bool>(type: "bit", nullable: false),
                    Sinequan = table.Column<bool>(type: "bit", nullable: false),
                    Tofranil = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_LessCommonAntidepressants", x => x.LessCommonAntidepressantsId);
                    table.ForeignKey(
                        name: "FK_LessCommonAntidepressants_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId",
                        column: x => x.PreviousPsychotropicMedicationMasterId,
                        principalSchema: "pat",
                        principalTable: "PreviousPsychotropicMedicationMaster",
                        principalColumn: "PreviousPsychotropicMedicationMasterId");
                });

            migrationBuilder.CreateTable(
                name: "MedicationOrAssistedTreatments",
                schema: "pat",
                columns: table => new
                {
                    MedicationOrAssistedTreatmentsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PreviousPsychotropicMedicationMasterId = table.Column<int>(type: "int", nullable: false),
                    Antabuse = table.Column<bool>(type: "bit", nullable: false),
                    Campral = table.Column<bool>(type: "bit", nullable: false),
                    Chantix = table.Column<bool>(type: "bit", nullable: false),
                    SuboxoneOrSubutex = table.Column<bool>(type: "bit", nullable: false),
                    Methadose = table.Column<bool>(type: "bit", nullable: false),
                    VivitrolOrRevia = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_MedicationOrAssistedTreatments", x => x.MedicationOrAssistedTreatmentsId);
                    table.ForeignKey(
                        name: "FK_MedicationOrAssistedTreatments_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId",
                        column: x => x.PreviousPsychotropicMedicationMasterId,
                        principalSchema: "pat",
                        principalTable: "PreviousPsychotropicMedicationMaster",
                        principalColumn: "PreviousPsychotropicMedicationMasterId");
                });

            migrationBuilder.CreateTable(
                name: "MoodStabilizersAntipsychotics",
                schema: "pat",
                columns: table => new
                {
                    MoodStabilizersAntipsychoticsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PreviousPsychotropicMedicationMasterId = table.Column<int>(type: "int", nullable: false),
                    Abilify = table.Column<bool>(type: "bit", nullable: false),
                    Caplyta = table.Column<bool>(type: "bit", nullable: false),
                    Clozaril = table.Column<bool>(type: "bit", nullable: false),
                    Fanapt = table.Column<bool>(type: "bit", nullable: false),
                    Geodon = table.Column<bool>(type: "bit", nullable: false),
                    Haldol = table.Column<bool>(type: "bit", nullable: false),
                    Invega = table.Column<bool>(type: "bit", nullable: false),
                    Latuda = table.Column<bool>(type: "bit", nullable: false),
                    Loxitane = table.Column<bool>(type: "bit", nullable: false),
                    Mellaril = table.Column<bool>(type: "bit", nullable: false),
                    Moban = table.Column<bool>(type: "bit", nullable: false),
                    Navane = table.Column<bool>(type: "bit", nullable: false),
                    Prolixin = table.Column<bool>(type: "bit", nullable: false),
                    Rexulti = table.Column<bool>(type: "bit", nullable: false),
                    Risperdal = table.Column<bool>(type: "bit", nullable: false),
                    Saphris = table.Column<bool>(type: "bit", nullable: false),
                    Seroquel = table.Column<bool>(type: "bit", nullable: false),
                    Stelazine = table.Column<bool>(type: "bit", nullable: false),
                    Thorazine = table.Column<bool>(type: "bit", nullable: false),
                    Trilafon = table.Column<bool>(type: "bit", nullable: false),
                    Vraylar = table.Column<bool>(type: "bit", nullable: false),
                    Zyprexa = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_MoodStabilizersAntipsychotics", x => x.MoodStabilizersAntipsychoticsId);
                    table.ForeignKey(
                        name: "FK_MoodStabilizersAntipsychotics_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId",
                        column: x => x.PreviousPsychotropicMedicationMasterId,
                        principalSchema: "pat",
                        principalTable: "PreviousPsychotropicMedicationMaster",
                        principalColumn: "PreviousPsychotropicMedicationMasterId");
                });

            migrationBuilder.CreateTable(
                name: "MoodStabilizersOrAnticonvulsants",
                schema: "pat",
                columns: table => new
                {
                    MoodStabilizersOrAnticonvulsantsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PreviousPsychotropicMedicationMasterId = table.Column<int>(type: "int", nullable: false),
                    Depakote = table.Column<bool>(type: "bit", nullable: false),
                    Lamictal = table.Column<bool>(type: "bit", nullable: false),
                    Lithium = table.Column<bool>(type: "bit", nullable: false),
                    Neurontin = table.Column<bool>(type: "bit", nullable: false),
                    Topamax = table.Column<bool>(type: "bit", nullable: false),
                    Trileptal = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_MoodStabilizersOrAnticonvulsants", x => x.MoodStabilizersOrAnticonvulsantsId);
                    table.ForeignKey(
                        name: "FK_MoodStabilizersOrAnticonvulsants_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId",
                        column: x => x.PreviousPsychotropicMedicationMasterId,
                        principalSchema: "pat",
                        principalTable: "PreviousPsychotropicMedicationMaster",
                        principalColumn: "PreviousPsychotropicMedicationMasterId");
                });

            migrationBuilder.CreateTable(
                name: "Others",
                schema: "pat",
                columns: table => new
                {
                    OtherPreviousPsychotropicMedicationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PreviousPsychotropicMedicationMasterId = table.Column<int>(type: "int", nullable: false),
                    OtherOne = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherTwo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherThree = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_Others", x => x.OtherPreviousPsychotropicMedicationId);
                    table.ForeignKey(
                        name: "FK_Others_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId",
                        column: x => x.PreviousPsychotropicMedicationMasterId,
                        principalSchema: "pat",
                        principalTable: "PreviousPsychotropicMedicationMaster",
                        principalColumn: "PreviousPsychotropicMedicationMasterId");
                });

            migrationBuilder.CreateTable(
                name: "Sedatives",
                schema: "pat",
                columns: table => new
                {
                    SedativesId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PreviousPsychotropicMedicationMasterId = table.Column<int>(type: "int", nullable: false),
                    Ambien = table.Column<bool>(type: "bit", nullable: false),
                    Belsomra = table.Column<bool>(type: "bit", nullable: false),
                    Dayvigo = table.Column<bool>(type: "bit", nullable: false),
                    Desyrel = table.Column<bool>(type: "bit", nullable: false),
                    Lunesta = table.Column<bool>(type: "bit", nullable: false),
                    Quviviq = table.Column<bool>(type: "bit", nullable: false),
                    Restoril = table.Column<bool>(type: "bit", nullable: false),
                    Rozerem = table.Column<bool>(type: "bit", nullable: false),
                    Sonata = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_Sedatives", x => x.SedativesId);
                    table.ForeignKey(
                        name: "FK_Sedatives_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId",
                        column: x => x.PreviousPsychotropicMedicationMasterId,
                        principalSchema: "pat",
                        principalTable: "PreviousPsychotropicMedicationMaster",
                        principalColumn: "PreviousPsychotropicMedicationMasterId");
                });

            migrationBuilder.CreateTable(
                name: "TranquilizersOrAntiAnxietyAgents",
                schema: "pat",
                columns: table => new
                {
                    TranquilizersOrAntiAnxietyAgentsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PreviousPsychotropicMedicationMasterId = table.Column<int>(type: "int", nullable: false),
                    Ativan = table.Column<bool>(type: "bit", nullable: false),
                    Buspar = table.Column<bool>(type: "bit", nullable: false),
                    Catapres = table.Column<bool>(type: "bit", nullable: false),
                    Halcion = table.Column<bool>(type: "bit", nullable: false),
                    Inderal = table.Column<bool>(type: "bit", nullable: false),
                    Klonopin = table.Column<bool>(type: "bit", nullable: false),
                    Librium = table.Column<bool>(type: "bit", nullable: false),
                    Serax = table.Column<bool>(type: "bit", nullable: false),
                    Tenormin = table.Column<bool>(type: "bit", nullable: false),
                    Tranxene = table.Column<bool>(type: "bit", nullable: false),
                    Valium = table.Column<bool>(type: "bit", nullable: false),
                    Vistaril = table.Column<bool>(type: "bit", nullable: false),
                    Xanax = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_TranquilizersOrAntiAnxietyAgents", x => x.TranquilizersOrAntiAnxietyAgentsId);
                    table.ForeignKey(
                        name: "FK_TranquilizersOrAntiAnxietyAgents_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId",
                        column: x => x.PreviousPsychotropicMedicationMasterId,
                        principalSchema: "pat",
                        principalTable: "PreviousPsychotropicMedicationMaster",
                        principalColumn: "PreviousPsychotropicMedicationMasterId");
                });

            migrationBuilder.CreateTable(
                name: "OtherSubstancesAbuseHistory",
                schema: "pat",
                columns: table => new
                {
                    OtherSubstancesAbuseHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubstanceAbuseHistoryId = table.Column<int>(type: "int", nullable: false),
                    YearUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HighestUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HistoryOfDetox = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LegalConsequences = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_OtherSubstancesAbuseHistory", x => x.OtherSubstancesAbuseHistoryId);
                    table.ForeignKey(
                        name: "FK_OtherSubstancesAbuseHistory_SubstanceAbuseHistory_SubstanceAbuseHistoryId",
                        column: x => x.SubstanceAbuseHistoryId,
                        principalSchema: "pat",
                        principalTable: "SubstanceAbuseHistory",
                        principalColumn: "SubstanceAbuseHistoryId");
                });

            migrationBuilder.CreateTable(
                name: "MasterCity",
                schema: "mst",
                columns: table => new
                {
                    CityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StateID = table.Column<int>(type: "int", nullable: true),
                    MasterStateStateId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_MasterCity", x => x.CityId);
                    table.ForeignKey(
                        name: "FK_MasterCity_MasterState_MasterStateStateId",
                        column: x => x.MasterStateStateId,
                        principalSchema: "mst",
                        principalTable: "MasterState",
                        principalColumn: "StateId");
                });

            migrationBuilder.CreateTable(
                name: "MentalType",
                schema: "prog",
                columns: table => new
                {
                    MentalTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExaminationTypeId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_MentalType", x => x.MentalTypeId);
                    table.ForeignKey(
                        name: "FK_MentalType_ExaminationType_ExaminationTypeId",
                        column: x => x.ExaminationTypeId,
                        principalSchema: "prog",
                        principalTable: "ExaminationType",
                        principalColumn: "ExaminationTypeId");
                });

            migrationBuilder.CreateTable(
                name: "ERACharge",
                schema: "clm",
                columns: table => new
                {
                    ERAChargeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChgId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FromDos = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Mod4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Paid = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Allowed = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ProcCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChargeAmt = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ThruDos = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mod1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mod3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mod2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Units = table.Column<int>(type: "int", nullable: true),
                    ERAClaimId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ERACharge", x => x.ERAChargeId);
                    table.ForeignKey(
                        name: "FK_ERACharge_ERAClaim_ERAClaimId",
                        column: x => x.ERAClaimId,
                        principalSchema: "clm",
                        principalTable: "ERAClaim",
                        principalColumn: "ERAClaimId");
                });

            migrationBuilder.CreateTable(
                name: "RecordingDetails",
                schema: "cms",
                columns: table => new
                {
                    RecordingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MeetingId = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsRecordingStarted = table.Column<bool>(type: "bit", nullable: false),
                    RecordingInfo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    taskId = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_RecordingDetails", x => x.RecordingId);
                    table.ForeignKey(
                        name: "FK_RecordingDetails_MeetingDetails_MeetingId",
                        column: x => x.MeetingId,
                        principalSchema: "cms",
                        principalTable: "MeetingDetails",
                        principalColumn: "MeetingId");
                });

            migrationBuilder.CreateTable(
                name: "DischargeNote",
                schema: "prog",
                columns: table => new
                {
                    DischargeNoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    StaffId = table.Column<int>(type: "int", nullable: true),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    ChiefComplaint = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DischargeDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TerminationReasonId = table.Column<int>(type: "int", nullable: true),
                    TreatmentSummary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssessmentId = table.Column<int>(type: "int", nullable: true),
                    Opportunities = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Signature = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: true),
                    CoSignature = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_DischargeNote", x => x.DischargeNoteId);
                    table.ForeignKey(
                        name: "FK_DischargeNote_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_DischargeNote_prog_ProgressNotesId",
                        column: x => x.ProgressNotesId,
                        principalSchema: "prog",
                        principalTable: "prog",
                        principalColumn: "ProgressNotesId");
                });

            migrationBuilder.CreateTable(
                name: "LateCancellation",
                schema: "prog",
                columns: table => new
                {
                    LateCancellationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    StaffId = table.Column<int>(type: "int", nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: false),
                    ReasonId = table.Column<int>(type: "int", nullable: false),
                    Notice = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Narrative = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssesmentId = table.Column<int>(type: "int", nullable: true),
                    AssessmentId = table.Column<int>(type: "int", nullable: false),
                    Signature = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: true),
                    CoSignature = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_LateCancellation", x => x.LateCancellationId);
                    table.ForeignKey(
                        name: "FK_LateCancellation_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_LateCancellation_prog_ProgressNotesId",
                        column: x => x.ProgressNotesId,
                        principalSchema: "prog",
                        principalTable: "prog",
                        principalColumn: "ProgressNotesId");
                });

            migrationBuilder.CreateTable(
                name: "PsychiatricEvaluationTable",
                schema: "prog",
                columns: table => new
                {
                    PsychiatricEvaluationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChiefComplaint = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    isInformedConsent = table.Column<bool>(type: "bit", nullable: false),
                    isPatientInfromedTocall = table.Column<bool>(type: "bit", nullable: false),
                    isPatientInfromedToPsychiatric = table.Column<bool>(type: "bit", nullable: false),
                    ClientAdvised = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    Signature = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: true),
                    Focus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Goal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModalityId = table.Column<int>(type: "int", nullable: true),
                    PsychotherapyId = table.Column<int>(type: "int", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CoSignature = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_PsychiatricEvaluationTable", x => x.PsychiatricEvaluationId);
                    table.ForeignKey(
                        name: "FK_PsychiatricEvaluationTable_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_PsychiatricEvaluationTable_prog_ProgressNotesId",
                        column: x => x.ProgressNotesId,
                        principalSchema: "prog",
                        principalTable: "prog",
                        principalColumn: "ProgressNotesId");
                });

            migrationBuilder.CreateTable(
                name: "PsychiatricProgressNote",
                schema: "prog",
                columns: table => new
                {
                    PsychiatricProgressNoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    StaffId = table.Column<int>(type: "int", nullable: true),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    ChiefComplaint = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HistoryOfPresentIlliness = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatesToHistory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PsychotherapyId = table.Column<int>(type: "int", nullable: true),
                    ModalityId = table.Column<int>(type: "int", nullable: true),
                    Goal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Focus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InformedConcent = table.Column<bool>(type: "bit", nullable: false),
                    ClientAdvisedToCall = table.Column<bool>(type: "bit", nullable: false),
                    ClientAdvisedToAdhere = table.Column<bool>(type: "bit", nullable: false),
                    Signature = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: true),
                    ClientAdvised = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeniesUpdatesToHistory = table.Column<bool>(type: "bit", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CoSignature = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_PsychiatricProgressNote", x => x.PsychiatricProgressNoteId);
                    table.ForeignKey(
                        name: "FK_PsychiatricProgressNote_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_PsychiatricProgressNote_prog_ProgressNotesId",
                        column: x => x.ProgressNotesId,
                        principalSchema: "prog",
                        principalTable: "prog",
                        principalColumn: "ProgressNotesId");
                });

            migrationBuilder.CreateTable(
                name: "TelephoneEncounterNote",
                schema: "prog",
                columns: table => new
                {
                    TelephoneEncounterNoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    StaffId = table.Column<int>(type: "int", nullable: true),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PatientDetails = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssessmentId = table.Column<int>(type: "int", nullable: true),
                    InformedConcent = table.Column<bool>(type: "bit", nullable: false),
                    ClientAdvisedToCall = table.Column<bool>(type: "bit", nullable: false),
                    ClientAdvisedToAdhere = table.Column<bool>(type: "bit", nullable: false),
                    Signature = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CoSignature = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_TelephoneEncounterNote", x => x.TelephoneEncounterNoteId);
                    table.ForeignKey(
                        name: "FK_TelephoneEncounterNote_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_TelephoneEncounterNote_prog_ProgressNotesId",
                        column: x => x.ProgressNotesId,
                        principalSchema: "prog",
                        principalTable: "prog",
                        principalColumn: "ProgressNotesId");
                });

            migrationBuilder.CreateTable(
                name: "TherapyIntakeNotes",
                schema: "prog",
                columns: table => new
                {
                    TherapyIntakeNotesId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    HistoryIllness = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Opportunities = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    Signature = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    StaffId = table.Column<int>(type: "int", nullable: true),
                    SuicideRiskPreventionId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    isInformedConsent = table.Column<int>(type: "int", nullable: true),
                    isPatientInfromedToPsychiatric = table.Column<int>(type: "int", nullable: true),
                    isPatientInfromedTocall = table.Column<int>(type: "int", nullable: true),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CoSignature = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_TherapyIntakeNotes", x => x.TherapyIntakeNotesId);
                    table.ForeignKey(
                        name: "FK_TherapyIntakeNotes_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_TherapyIntakeNotes_prog_ProgressNotesId",
                        column: x => x.ProgressNotesId,
                        principalSchema: "prog",
                        principalTable: "prog",
                        principalColumn: "ProgressNotesId");
                });

            migrationBuilder.CreateTable(
                name: "TherapyProgressNotes",
                schema: "prog",
                columns: table => new
                {
                    TherapyProgressNotesId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    StaffId = table.Column<int>(type: "int", nullable: true),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    Opportunities = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Homework = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Signature = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsInformedConsent = table.Column<bool>(type: "bit", nullable: false),
                    IsPatientInfromedToCall = table.Column<bool>(type: "bit", nullable: false),
                    IsPatientInfromedToPsychiatric = table.Column<bool>(type: "bit", nullable: false),
                    ProgressNotesId = table.Column<int>(type: "int", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CoSignature = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_TherapyProgressNotes", x => x.TherapyProgressNotesId);
                    table.ForeignKey(
                        name: "FK_TherapyProgressNotes_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_TherapyProgressNotes_prog_ProgressNotesId",
                        column: x => x.ProgressNotesId,
                        principalSchema: "prog",
                        principalTable: "prog",
                        principalColumn: "ProgressNotesId");
                });

            migrationBuilder.CreateTable(
                name: "TreatmentFocus",
                schema: "prog",
                columns: table => new
                {
                    TreatmentFocusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Focus = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Goals = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Strengths = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Interventions = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ClientComments = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    OrgMemberId = table.Column<int>(type: "int", nullable: true),
                    ProgressNoteId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_TreatmentFocus", x => x.TreatmentFocusId);
                    table.ForeignKey(
                        name: "FK_TreatmentFocus_prog_ProgressNoteId",
                        column: x => x.ProgressNoteId,
                        principalSchema: "prog",
                        principalTable: "prog",
                        principalColumn: "ProgressNotesId");
                });

            migrationBuilder.CreateTable(
                name: "TreatmentGoal",
                schema: "prog",
                columns: table => new
                {
                    TreatmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TreatmentGoalSet = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Interventions = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    progressEvaluation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    OrgMemberId = table.Column<int>(type: "int", nullable: true),
                    ProgressNoteId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_TreatmentGoal", x => x.TreatmentId);
                    table.ForeignKey(
                        name: "FK_TreatmentGoal_prog_ProgressNoteId",
                        column: x => x.ProgressNoteId,
                        principalSchema: "prog",
                        principalTable: "prog",
                        principalColumn: "ProgressNotesId");
                });

            migrationBuilder.CreateTable(
                name: "Claims",
                schema: "clm",
                columns: table => new
                {
                    ClaimId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DOS = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ServiceLocationID = table.Column<int>(type: "int", nullable: true),
                    ClaimStatus = table.Column<int>(type: "int", nullable: true),
                    ProviderId = table.Column<int>(type: "int", nullable: true),
                    RenderingProviderId = table.Column<int>(type: "int", nullable: true),
                    PatientInsuranceId = table.Column<int>(type: "int", nullable: true),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    OfficeAddressID = table.Column<int>(type: "int", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    CustomAddress = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PatientAddressID = table.Column<int>(type: "int", nullable: false),
                    AdditionalClaimInfo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SubmissionType = table.Column<int>(type: "int", nullable: true),
                    SubmittedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClaimPaymentStatus = table.Column<int>(type: "int", nullable: true),
                    ClaimSettledDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClientInfoId = table.Column<int>(type: "int", nullable: true),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    Filename = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PatNameForIns = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsPatientResponsible = table.Column<bool>(type: "bit", nullable: true),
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
                    table.PrimaryKey("PK_Claims", x => x.ClaimId);
                    table.ForeignKey(
                        name: "FK_Claims_ClientAddressContactInfo_PatientAddressID",
                        column: x => x.PatientAddressID,
                        principalSchema: "pat",
                        principalTable: "ClientAddressContactInfo",
                        principalColumn: "ClientAddressContactInfoId");
                    table.ForeignKey(
                        name: "FK_Claims_ClientInfo_ClientInfoId",
                        column: x => x.ClientInfoId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_Claims_ClientInsuranceAndSubscriberInfo_PatientInsuranceId",
                        column: x => x.PatientInsuranceId,
                        principalSchema: "pat",
                        principalTable: "ClientInsuranceAndSubscriberInfo",
                        principalColumn: "ClientInsuranceAndSubscriberInfoId");
                    table.ForeignKey(
                        name: "FK_Claims_MasterClaimStatus_ClaimStatus",
                        column: x => x.ClaimStatus,
                        principalSchema: "mst",
                        principalTable: "MasterClaimStatus",
                        principalColumn: "MasterClaimStatusId");
                    table.ForeignKey(
                        name: "FK_Claims_OrgMemberInfo_ProviderId",
                        column: x => x.ProviderId,
                        principalSchema: "org",
                        principalTable: "OrgMemberInfo",
                        principalColumn: "OrgMemberId");
                    table.ForeignKey(
                        name: "FK_Claims_OrgMemberInfo_RenderingProviderId",
                        column: x => x.RenderingProviderId,
                        principalSchema: "org",
                        principalTable: "OrgMemberInfo",
                        principalColumn: "OrgMemberId");
                });

            migrationBuilder.CreateTable(
                name: "ERAAdjustments",
                schema: "clm",
                columns: table => new
                {
                    ERAAdjustmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Group = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChargeId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ERAAdjustments", x => x.ERAAdjustmentId);
                    table.ForeignKey(
                        name: "FK_ERAAdjustments_ERACharge_ChargeId",
                        column: x => x.ChargeId,
                        principalSchema: "clm",
                        principalTable: "ERACharge",
                        principalColumn: "ERAChargeId");
                });

            migrationBuilder.CreateTable(
                name: "ClaimInsuranceInfo",
                schema: "clm",
                columns: table => new
                {
                    ClaimInsuranceInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientInsuranceId = table.Column<int>(type: "int", nullable: true),
                    ClaimId = table.Column<int>(type: "int", nullable: true),
                    InsuranceCompanyName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InsuranceCompanyAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InsuranceID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InsuranceEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InsuranceIssueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InsuranceGroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InsurancePlanName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    InsuranceIdNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrimaryInsuranceNotes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAndInsuredPersonSame = table.Column<bool>(type: "bit", nullable: true),
                    InsuranceTypeId = table.Column<int>(type: "int", nullable: false),
                    Copay = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Coinsurance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Deductible = table.Column<bool>(type: "bit", nullable: true),
                    InsuranceCompanyId = table.Column<int>(type: "int", nullable: false),
                    LastSubmittedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_ClaimInsuranceInfo", x => x.ClaimInsuranceInfoId);
                    table.ForeignKey(
                        name: "FK_ClaimInsuranceInfo_Claims_ClaimId",
                        column: x => x.ClaimId,
                        principalSchema: "clm",
                        principalTable: "Claims",
                        principalColumn: "ClaimId");
                    table.ForeignKey(
                        name: "FK_ClaimInsuranceInfo_ClientInsuranceAndSubscriberInfo_PatientInsuranceId",
                        column: x => x.PatientInsuranceId,
                        principalSchema: "pat",
                        principalTable: "ClientInsuranceAndSubscriberInfo",
                        principalColumn: "ClientInsuranceAndSubscriberInfoId");
                });

            migrationBuilder.CreateTable(
                name: "ClaimServiceLine",
                schema: "clm",
                columns: table => new
                {
                    ClaimServiceLineId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClaimId = table.Column<int>(type: "int", nullable: false),
                    ServiceCode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Modifier1 = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true),
                    RateModifier1 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Modifier2 = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true),
                    RateModifier2 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Modifier3 = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true),
                    RateModifier3 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Modifier4 = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true),
                    RateModifier4 = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiagnosisCodePointer1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiagnosisCodePointer2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiagnosisCodePointer3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiagnosisCodePointer4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AuthorizationNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsBillable = table.Column<bool>(type: "bit", nullable: true),
                    IsPatientResponsible = table.Column<bool>(type: "bit", nullable: true),
                    ClinicianId = table.Column<int>(type: "int", nullable: true),
                    RenderingProviderId = table.Column<int>(type: "int", nullable: true),
                    CustomAddress = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CustomAddressID = table.Column<int>(type: "int", nullable: true),
                    OfficeAddressID = table.Column<int>(type: "int", nullable: true),
                    AppointmentTypeId = table.Column<int>(type: "int", nullable: true),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: true),
                    PlaceOfService = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ClaimServiceLine", x => x.ClaimServiceLineId);
                    table.ForeignKey(
                        name: "FK_ClaimServiceLine_Claims_ClaimId",
                        column: x => x.ClaimId,
                        principalSchema: "clm",
                        principalTable: "Claims",
                        principalColumn: "ClaimId");
                    table.ForeignKey(
                        name: "FK_ClaimServiceLine_OrgMemberInfo_ClinicianId",
                        column: x => x.ClinicianId,
                        principalSchema: "org",
                        principalTable: "OrgMemberInfo",
                        principalColumn: "OrgMemberId");
                    table.ForeignKey(
                        name: "FK_ClaimServiceLine_OrgMemberInfo_RenderingProviderId",
                        column: x => x.RenderingProviderId,
                        principalSchema: "org",
                        principalTable: "OrgMemberInfo",
                        principalColumn: "OrgMemberId");
                });

            migrationBuilder.CreateTable(
                name: "NotesForClaim",
                schema: "clm",
                columns: table => new
                {
                    NotesForClaimId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClaimServiceLineId = table.Column<int>(type: "int", nullable: true),
                    notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_NotesForClaim", x => x.NotesForClaimId);
                    table.ForeignKey(
                        name: "FK_NotesForClaim_Claims_ClaimId",
                        column: x => x.ClaimId,
                        principalSchema: "clm",
                        principalTable: "Claims",
                        principalColumn: "ClaimId");
                });

            migrationBuilder.CreateTable(
                name: "SubmittedClaims",
                schema: "clm",
                columns: table => new
                {
                    SubmittedClaimId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchClaimId = table.Column<int>(type: "int", nullable: true),
                    ClaimId = table.Column<int>(type: "int", nullable: true),
                    PatientInsuranceId = table.Column<int>(type: "int", nullable: true),
                    PatNameForIns = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsuranceTypeId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_SubmittedClaims", x => x.SubmittedClaimId);
                    table.ForeignKey(
                        name: "FK_SubmittedClaims_BatchClaims_BatchClaimId",
                        column: x => x.BatchClaimId,
                        principalSchema: "clm",
                        principalTable: "BatchClaims",
                        principalColumn: "BatchClaimId");
                    table.ForeignKey(
                        name: "FK_SubmittedClaims_Claims_ClaimId",
                        column: x => x.ClaimId,
                        principalSchema: "clm",
                        principalTable: "Claims",
                        principalColumn: "ClaimId");
                    table.ForeignKey(
                        name: "FK_SubmittedClaims_ClientInsuranceAndSubscriberInfo_PatientInsuranceId",
                        column: x => x.PatientInsuranceId,
                        principalSchema: "pat",
                        principalTable: "ClientInsuranceAndSubscriberInfo",
                        principalColumn: "ClientInsuranceAndSubscriberInfoId");
                });

            migrationBuilder.CreateTable(
                name: "AddonPaymentInfo",
                schema: "pay",
                columns: table => new
                {
                    AddonPaymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    AppoinmentId = table.Column<int>(type: "int", nullable: true),
                    AppointmentTypeInfoId = table.Column<int>(type: "int", nullable: true),
                    AddonCPTAmount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimServiceLineId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_AddonPaymentInfo", x => x.AddonPaymentId);
                    table.ForeignKey(
                        name: "FK_AddonPaymentInfo_ClaimServiceLine_ClaimServiceLineId",
                        column: x => x.ClaimServiceLineId,
                        principalSchema: "clm",
                        principalTable: "ClaimServiceLine",
                        principalColumn: "ClaimServiceLineId");
                    table.ForeignKey(
                        name: "FK_AddonPaymentInfo_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ClaimServiceLinePaymentDetails",
                schema: "clm",
                columns: table => new
                {
                    ClaimServiceLinePaymentDetailsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceLineId = table.Column<int>(type: "int", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DescriptionType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PaymentTypeId = table.Column<int>(type: "int", nullable: true),
                    AdjustmentGroupCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AdjustmentReasonCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PatientInsuranceId = table.Column<int>(type: "int", nullable: true),
                    PatientId = table.Column<int>(type: "int", nullable: true),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreditDebitFlagCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    PaymentMethodCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    EDIReferenceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ResponseProductionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SenderDFIType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    SenderDFINumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SenderAccountNumberQualifier = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    SenderAccountNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReceiverDFIType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ReceiverDFINumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReceiverAccountNumberQualifier = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ReceiverAccountNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ClaimStatusCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ERAClaimId = table.Column<int>(type: "int", nullable: false),
                    PaymentCheckDetail = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ERAAdjustmentId = table.Column<int>(type: "int", nullable: true),
                    InsuranceTypeId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ClaimServiceLinePaymentDetails", x => x.ClaimServiceLinePaymentDetailsId);
                    table.ForeignKey(
                        name: "FK_ClaimServiceLinePaymentDetails_ClaimServiceLine_ServiceLineId",
                        column: x => x.ServiceLineId,
                        principalSchema: "clm",
                        principalTable: "ClaimServiceLine",
                        principalColumn: "ClaimServiceLineId");
                    table.ForeignKey(
                        name: "FK_ClaimServiceLinePaymentDetails_ClientInfo_PatientId",
                        column: x => x.PatientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                    table.ForeignKey(
                        name: "FK_ClaimServiceLinePaymentDetails_ClientInsuranceAndSubscriberInfo_PatientInsuranceId",
                        column: x => x.PatientInsuranceId,
                        principalSchema: "pat",
                        principalTable: "ClientInsuranceAndSubscriberInfo",
                        principalColumn: "ClientInsuranceAndSubscriberInfoId");
                    table.ForeignKey(
                        name: "FK_ClaimServiceLinePaymentDetails_MasterPaymentTypes_PaymentTypeId",
                        column: x => x.PaymentTypeId,
                        principalSchema: "mst",
                        principalTable: "MasterPaymentTypes",
                        principalColumn: "MasterPaymentTypeId");
                });

            migrationBuilder.CreateTable(
                name: "PaymentInfo",
                schema: "pay",
                columns: table => new
                {
                    PaymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    Amount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppoinmentId = table.Column<int>(type: "int", nullable: true),
                    PayemntType = table.Column<int>(type: "int", nullable: true),
                    PrimaryCPTAmount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimServiceLineId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_PaymentInfo", x => x.PaymentId);
                    table.ForeignKey(
                        name: "FK_PaymentInfo_ClaimServiceLine_ClaimServiceLineId",
                        column: x => x.ClaimServiceLineId,
                        principalSchema: "clm",
                        principalTable: "ClaimServiceLine",
                        principalColumn: "ClaimServiceLineId");
                    table.ForeignKey(
                        name: "FK_PaymentInfo_ClientInfo_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "pat",
                        principalTable: "ClientInfo",
                        principalColumn: "ClientId");
                });

            migrationBuilder.CreateTable(
                name: "ClaimSubmittedServiceLines",
                schema: "clm",
                columns: table => new
                {
                    ClaimSubmittedServiceLineId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClaimServiceLineId = table.Column<int>(type: "int", nullable: false),
                    SubmittedClaimId = table.Column<int>(type: "int", nullable: false),
                    AmountCharged = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ServiceUnit = table.Column<int>(type: "int", nullable: false),
                    ServiceCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Modifier1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Modifier2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Modifier3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Modifier4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AuthorizationNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiagnosisCodePointer1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiagnosisCodePointer2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiagnosisCodePointer3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiagnosisCodePointer4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlaceOfService = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_ClaimSubmittedServiceLines", x => x.ClaimSubmittedServiceLineId);
                    table.ForeignKey(
                        name: "FK_ClaimSubmittedServiceLines_ClaimServiceLine_ClaimServiceLineId",
                        column: x => x.ClaimServiceLineId,
                        principalSchema: "clm",
                        principalTable: "ClaimServiceLine",
                        principalColumn: "ClaimServiceLineId");
                    table.ForeignKey(
                        name: "FK_ClaimSubmittedServiceLines_SubmittedClaims_SubmittedClaimId",
                        column: x => x.SubmittedClaimId,
                        principalSchema: "clm",
                        principalTable: "SubmittedClaims",
                        principalColumn: "SubmittedClaimId");
                });

            migrationBuilder.CreateTable(
                name: "SubmittedClaimInsuranceInfo",
                schema: "clm",
                columns: table => new
                {
                    SubmittedClaimInsuranceInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClaimInsuranceInfoId = table.Column<int>(type: "int", nullable: true),
                    SubmittedClaimId = table.Column<int>(type: "int", nullable: true),
                    InsuranceCompanyName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InsuranceCompanyAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InsuranceID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InsuranceEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InsuranceIssueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InsuranceGroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InsurancePlanName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    InsuranceIdNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrimaryInsuranceNotes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAndInsuredPersonSame = table.Column<bool>(type: "bit", nullable: true),
                    InsuranceTypeId = table.Column<int>(type: "int", nullable: false),
                    Copay = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Coinsurance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Deductible = table.Column<bool>(type: "bit", nullable: true),
                    InsuranceCompanyId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_SubmittedClaimInsuranceInfo", x => x.SubmittedClaimInsuranceInfoId);
                    table.ForeignKey(
                        name: "FK_SubmittedClaimInsuranceInfo_ClaimInsuranceInfo_ClaimInsuranceInfoId",
                        column: x => x.ClaimInsuranceInfoId,
                        principalSchema: "clm",
                        principalTable: "ClaimInsuranceInfo",
                        principalColumn: "ClaimInsuranceInfoId");
                    table.ForeignKey(
                        name: "FK_SubmittedClaimInsuranceInfo_SubmittedClaims_SubmittedClaimId",
                        column: x => x.SubmittedClaimId,
                        principalSchema: "clm",
                        principalTable: "SubmittedClaims",
                        principalColumn: "SubmittedClaimId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AddonPaymentInfo_ClaimServiceLineId",
                schema: "pay",
                table: "AddonPaymentInfo",
                column: "ClaimServiceLineId");

            migrationBuilder.CreateIndex(
                name: "IX_AddonPaymentInfo_ClientId",
                schema: "pay",
                table: "AddonPaymentInfo",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ADHDOrPsychostimulants_PreviousPsychotropicMedicationMasterId",
                schema: "pat",
                table: "ADHDOrPsychostimulants",
                column: "PreviousPsychotropicMedicationMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_Assessment_ClientId",
                schema: "prog",
                table: "Assessment",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogColumn_AuditLogTableId",
                schema: "org",
                table: "AuditLogColumn",
                column: "AuditLogTableId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchClaims_ClearingHouseId",
                schema: "clm",
                table: "BatchClaims",
                column: "ClearingHouseId");

            migrationBuilder.CreateIndex(
                name: "IX_Benefits_EligibilityCheckId",
                schema: "clm",
                table: "Benefits",
                column: "EligibilityCheckId");

            migrationBuilder.CreateIndex(
                name: "IX_CalenderSelectedProviders_CalendarTrackRecordsId",
                schema: "org",
                table: "CalenderSelectedProviders",
                column: "CalendarTrackRecordsId");

            migrationBuilder.CreateIndex(
                name: "IX_CardInfo_ClientId",
                schema: "pay",
                table: "CardInfo",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeInfo_ClientId",
                schema: "pay",
                table: "ChargeInfo",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatConnectedUser_UserId",
                schema: "cms",
                table: "ChatConnectedUser",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimInsuranceInfo_ClaimId",
                schema: "clm",
                table: "ClaimInsuranceInfo",
                column: "ClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimInsuranceInfo_PatientInsuranceId",
                schema: "clm",
                table: "ClaimInsuranceInfo",
                column: "PatientInsuranceId");

            migrationBuilder.CreateIndex(
                name: "IX_Claims_ClaimStatus",
                schema: "clm",
                table: "Claims",
                column: "ClaimStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Claims_ClientInfoId",
                schema: "clm",
                table: "Claims",
                column: "ClientInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_Claims_PatientAddressID",
                schema: "clm",
                table: "Claims",
                column: "PatientAddressID");

            migrationBuilder.CreateIndex(
                name: "IX_Claims_PatientInsuranceId",
                schema: "clm",
                table: "Claims",
                column: "PatientInsuranceId");

            migrationBuilder.CreateIndex(
                name: "IX_Claims_ProviderId",
                schema: "clm",
                table: "Claims",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_Claims_RenderingProviderId",
                schema: "clm",
                table: "Claims",
                column: "RenderingProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimServiceLine_ClaimId",
                schema: "clm",
                table: "ClaimServiceLine",
                column: "ClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimServiceLine_ClinicianId",
                schema: "clm",
                table: "ClaimServiceLine",
                column: "ClinicianId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimServiceLine_RenderingProviderId",
                schema: "clm",
                table: "ClaimServiceLine",
                column: "RenderingProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimServiceLinePaymentDetails_PatientId",
                schema: "clm",
                table: "ClaimServiceLinePaymentDetails",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimServiceLinePaymentDetails_PatientInsuranceId",
                schema: "clm",
                table: "ClaimServiceLinePaymentDetails",
                column: "PatientInsuranceId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimServiceLinePaymentDetails_PaymentTypeId",
                schema: "clm",
                table: "ClaimServiceLinePaymentDetails",
                column: "PaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimServiceLinePaymentDetails_ServiceLineId",
                schema: "clm",
                table: "ClaimServiceLinePaymentDetails",
                column: "ServiceLineId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimSubmittedServiceLines_ClaimServiceLineId",
                schema: "clm",
                table: "ClaimSubmittedServiceLines",
                column: "ClaimServiceLineId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimSubmittedServiceLines_SubmittedClaimId",
                schema: "clm",
                table: "ClaimSubmittedServiceLines",
                column: "SubmittedClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimUploadResponse_EncounterId",
                schema: "clm",
                table: "ClaimUploadResponse",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimUploadResponse_PatientId",
                schema: "clm",
                table: "ClaimUploadResponse",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientAddressContactInfo_ClientId",
                schema: "pat",
                table: "ClientAddressContactInfo",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientAppointments_ClientId",
                schema: "pat",
                table: "ClientAppointments",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientContactInfo_ClientId",
                schema: "pat",
                table: "ClientContactInfo",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientDocuments_ClientId",
                schema: "pat",
                table: "ClientDocuments",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientEmergencyContacts_ClientId",
                schema: "pat",
                table: "ClientEmergencyContacts",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientInsuranceAndSubscriberInfo_ClientInsurancesInfoClientInsurancesInfoId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo",
                column: "ClientInsurancesInfoClientInsurancesInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientInsuranceAndSubscriberInfo_InsuredPersonDetailsInsuredPersonId",
                schema: "pat",
                table: "ClientInsuranceAndSubscriberInfo",
                column: "InsuredPersonDetailsInsuredPersonId");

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

            migrationBuilder.CreateIndex(
                name: "IX_ClientMailingAddress_ClientId",
                schema: "pat",
                table: "ClientMailingAddress",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientTreatmentDocument_ClientId",
                schema: "pat",
                table: "ClientTreatmentDocument",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientTreatmentDocumentDetails_ClientTreatmentDocId",
                schema: "pat",
                table: "ClientTreatmentDocumentDetails",
                column: "ClientTreatmentDocId");

            migrationBuilder.CreateIndex(
                name: "IX_CognitiveEnhancers_PreviousPsychotropicMedicationMasterId",
                schema: "pat",
                table: "CognitiveEnhancers",
                column: "PreviousPsychotropicMedicationMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_CommonAntidepressants_PreviousPsychotropicMedicationMasterId",
                schema: "pat",
                table: "CommonAntidepressants",
                column: "PreviousPsychotropicMedicationMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_Consents_ClientId",
                schema: "pat",
                table: "Consents",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerInfo_ClientId",
                schema: "pay",
                table: "CustomerInfo",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_DevelopmentalHistory_ClientId",
                schema: "pat",
                table: "DevelopmentalHistory",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_DischargeNote_ClientId",
                schema: "prog",
                table: "DischargeNote",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_DischargeNote_ProgressNotesId",
                schema: "prog",
                table: "DischargeNote",
                column: "ProgressNotesId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationalWorkHistory_ClientId",
                schema: "pat",
                table: "EducationalWorkHistory",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_EmargencyContactNotification_PatientEmergencyContactsId",
                schema: "org",
                table: "EmargencyContactNotification",
                column: "PatientEmergencyContactsId");

            migrationBuilder.CreateIndex(
                name: "IX_ERAAdjustments_ChargeId",
                schema: "clm",
                table: "ERAAdjustments",
                column: "ChargeId");

            migrationBuilder.CreateIndex(
                name: "IX_ERACharge_ERAClaimId",
                schema: "clm",
                table: "ERACharge",
                column: "ERAClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_ERAClaim_PaymentId",
                schema: "clm",
                table: "ERAClaim",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_ExaminationType_MentalStatusExaminationId",
                schema: "prog",
                table: "ExaminationType",
                column: "MentalStatusExaminationId");

            migrationBuilder.CreateIndex(
                name: "IX_FamilyPsychiatricHistory_ClientId",
                schema: "pat",
                table: "FamilyPsychiatricHistory",
                column: "ClientId");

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
                name: "IX_HistoryOfAbuse_ClientId",
                schema: "pat",
                table: "HistoryOfAbuse",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoryOfPresentIllness_ClientId",
                schema: "prog",
                table: "HistoryOfPresentIllness",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Labs_ClientId",
                schema: "prog",
                table: "Labs",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_LateCancellation_ClientId",
                schema: "prog",
                table: "LateCancellation",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_LateCancellation_ProgressNotesId",
                schema: "prog",
                table: "LateCancellation",
                column: "ProgressNotesId");

            migrationBuilder.CreateIndex(
                name: "IX_LessCommonAntidepressants_PreviousPsychotropicMedicationMasterId",
                schema: "pat",
                table: "LessCommonAntidepressants",
                column: "PreviousPsychotropicMedicationMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterCity_MasterStateStateId",
                schema: "mst",
                table: "MasterCity",
                column: "MasterStateStateId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterState_CountryID",
                schema: "mst",
                table: "MasterState",
                column: "CountryID");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalHistory_ClientId",
                schema: "pat",
                table: "MedicalHistory",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicationOrAssistedTreatments_PreviousPsychotropicMedicationMasterId",
                schema: "pat",
                table: "MedicationOrAssistedTreatments",
                column: "PreviousPsychotropicMedicationMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingDetails_AppointmentId",
                schema: "cms",
                table: "MeetingDetails",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_MentalExamination_ClientId",
                schema: "prog",
                table: "MentalExamination",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_MentalType_ExaminationTypeId",
                schema: "prog",
                table: "MentalType",
                column: "ExaminationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Message_MessageID1",
                schema: "dbo",
                table: "Message",
                column: "MessageID1");

            migrationBuilder.CreateIndex(
                name: "IX_MessageDocuments_MessageID",
                schema: "dbo",
                table: "MessageDocuments",
                column: "MessageID");

            migrationBuilder.CreateIndex(
                name: "IX_MessageRecepient_MessageId",
                schema: "dbo",
                table: "MessageRecepient",
                column: "MessageId");

            migrationBuilder.CreateIndex(
                name: "IX_MiscellaneousNote_ClientId",
                schema: "prog",
                table: "MiscellaneousNote",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_MoodStabilizersAntipsychotics_PreviousPsychotropicMedicationMasterId",
                schema: "pat",
                table: "MoodStabilizersAntipsychotics",
                column: "PreviousPsychotropicMedicationMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_MoodStabilizersOrAnticonvulsants_PreviousPsychotropicMedicationMasterId",
                schema: "pat",
                table: "MoodStabilizersOrAnticonvulsants",
                column: "PreviousPsychotropicMedicationMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_NotesForClaim_ClaimId",
                schema: "clm",
                table: "NotesForClaim",
                column: "ClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_OpenTokSettings_UpdatedBy",
                schema: "cms",
                table: "OpenTokSettings",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_OpenTokSettings_User_CreatedByUserId",
                schema: "cms",
                table: "OpenTokSettings",
                column: "User_CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_OpenTokSettings_User_DeletedByUserId",
                schema: "cms",
                table: "OpenTokSettings",
                column: "User_DeletedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgFacilitySetupPayToAddress_OrgFacilitiesSetupId",
                schema: "org",
                table: "OrgFacilitySetupPayToAddress",
                column: "OrgFacilitiesSetupId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgGuardianDetails_ClientId",
                schema: "org",
                table: "OrgGuardianDetails",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgMemberContactInfo_OrgMemberId",
                schema: "org",
                table: "OrgMemberContactInfo",
                column: "OrgMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgMemberContactInfoLocation_OrgMemberId",
                schema: "org",
                table: "OrgMemberContactInfoLocation",
                column: "OrgMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgMemberEducationAndCred_OrgMemberId",
                schema: "org",
                table: "OrgMemberEducationAndCred",
                column: "OrgMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_OrgMembersDetails_OrgMemberUserId",
                schema: "org",
                table: "OrgMembersDetails",
                column: "OrgMemberUserId");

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

            migrationBuilder.CreateIndex(
                name: "IX_Others_PreviousPsychotropicMedicationMasterId",
                schema: "pat",
                table: "Others",
                column: "PreviousPsychotropicMedicationMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_OtherSocialHistory_ClientId",
                schema: "pat",
                table: "OtherSocialHistory",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_OtherSubstancesAbuseHistory_SubstanceAbuseHistoryId",
                schema: "pat",
                table: "OtherSubstancesAbuseHistory",
                column: "SubstanceAbuseHistoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointment_ClientId",
                schema: "pat",
                table: "PatientAppointment",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointmentHistory_AppointmentId",
                schema: "pat",
                table: "PatientAppointmentHistory",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointmentHistory_ClientId",
                schema: "pat",
                table: "PatientAppointmentHistory",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAppointmentHistory_OrgMemberId",
                schema: "pat",
                table: "PatientAppointmentHistory",
                column: "OrgMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientEmergencyContact_ClientId",
                schema: "org",
                table: "PatientEmergencyContact",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientEncounter_AppointmentTypeId",
                schema: "clm",
                table: "PatientEncounter",
                column: "AppointmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientEncounter_OfficeAddressID",
                schema: "clm",
                table: "PatientEncounter",
                column: "OfficeAddressID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientEncounter_PatientAppointmentId",
                schema: "clm",
                table: "PatientEncounter",
                column: "PatientAppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientEncounter_PatientID",
                schema: "clm",
                table: "PatientEncounter",
                column: "PatientID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientEncounter_StaffID",
                schema: "clm",
                table: "PatientEncounter",
                column: "StaffID");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentInfo_ClaimServiceLineId",
                schema: "pay",
                table: "PaymentInfo",
                column: "ClaimServiceLineId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentInfo_ClientId",
                schema: "pay",
                table: "PaymentInfo",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_PreviousPsychotropicMedicationMaster_ClientId",
                schema: "pat",
                table: "PreviousPsychotropicMedicationMaster",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_prog_AppointmentId",
                schema: "prog",
                table: "prog",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_prog_ClientId",
                schema: "prog",
                table: "prog",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_prog_ProviderId",
                schema: "prog",
                table: "prog",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_prog_RecurringAppointmentId",
                schema: "prog",
                table: "prog",
                column: "RecurringAppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProgressNoteAllergy_AssessmentId",
                schema: "prog",
                table: "ProgressNoteAllergy",
                column: "AssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProgressNoteDiagnosis_AssessmentId",
                schema: "prog",
                table: "ProgressNoteDiagnosis",
                column: "AssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProgressNoteMedication_AssessmentId",
                schema: "prog",
                table: "ProgressNoteMedication",
                column: "AssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PsychiatricEvaluationTable_ClientId",
                schema: "prog",
                table: "PsychiatricEvaluationTable",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_PsychiatricEvaluationTable_ProgressNotesId",
                schema: "prog",
                table: "PsychiatricEvaluationTable",
                column: "ProgressNotesId");

            migrationBuilder.CreateIndex(
                name: "IX_PsychiatricHistory_ClientId",
                schema: "pat",
                table: "PsychiatricHistory",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_PsychiatricProgressNote_ClientId",
                schema: "prog",
                table: "PsychiatricProgressNote",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_PsychiatricProgressNote_ProgressNotesId",
                schema: "prog",
                table: "PsychiatricProgressNote",
                column: "ProgressNotesId");

            migrationBuilder.CreateIndex(
                name: "IX_Psychotherapy_ClientId",
                schema: "prog",
                table: "Psychotherapy",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_RecordingDetails_MeetingId",
                schema: "cms",
                table: "RecordingDetails",
                column: "MeetingId");

            migrationBuilder.CreateIndex(
                name: "IX_RelationShipHistory_ClientId",
                schema: "pat",
                table: "RelationShipHistory",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ReleaseOfInformationInfo_ClientId",
                schema: "pat",
                table: "ReleaseOfInformationInfo",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewOfSystems_ClientId",
                schema: "prog",
                table: "ReviewOfSystems",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ScreeningToolAnswers_ClientId",
                schema: "org",
                table: "ScreeningToolAnswers",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ScreeningToolInfo_ClientId",
                schema: "org",
                table: "ScreeningToolInfo",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Sedatives_PreviousPsychotropicMedicationMasterId",
                schema: "pat",
                table: "Sedatives",
                column: "PreviousPsychotropicMedicationMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_SubmittedClaimInsuranceInfo_ClaimInsuranceInfoId",
                schema: "clm",
                table: "SubmittedClaimInsuranceInfo",
                column: "ClaimInsuranceInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_SubmittedClaimInsuranceInfo_SubmittedClaimId",
                schema: "clm",
                table: "SubmittedClaimInsuranceInfo",
                column: "SubmittedClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_SubmittedClaims_BatchClaimId",
                schema: "clm",
                table: "SubmittedClaims",
                column: "BatchClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_SubmittedClaims_ClaimId",
                schema: "clm",
                table: "SubmittedClaims",
                column: "ClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_SubmittedClaims_PatientInsuranceId",
                schema: "clm",
                table: "SubmittedClaims",
                column: "PatientInsuranceId");

            migrationBuilder.CreateIndex(
                name: "IX_SubstanceAbuseHistory_ClientId",
                schema: "pat",
                table: "SubstanceAbuseHistory",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_SuicideAndPrevention_ClientId",
                schema: "prog",
                table: "SuicideAndPrevention",
                column: "ClientId");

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

            migrationBuilder.CreateIndex(
                name: "IX_TelephoneEncounterNote_ClientId",
                schema: "prog",
                table: "TelephoneEncounterNote",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_TelephoneEncounterNote_ProgressNotesId",
                schema: "prog",
                table: "TelephoneEncounterNote",
                column: "ProgressNotesId");

            migrationBuilder.CreateIndex(
                name: "IX_TherapyIntakeNotes_ClientId",
                schema: "prog",
                table: "TherapyIntakeNotes",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_TherapyIntakeNotes_ProgressNotesId",
                schema: "prog",
                table: "TherapyIntakeNotes",
                column: "ProgressNotesId");

            migrationBuilder.CreateIndex(
                name: "IX_TherapyProgressNotes_ClientId",
                schema: "prog",
                table: "TherapyProgressNotes",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_TherapyProgressNotes_ProgressNotesId",
                schema: "prog",
                table: "TherapyProgressNotes",
                column: "ProgressNotesId");

            migrationBuilder.CreateIndex(
                name: "IX_TranquilizersOrAntiAnxietyAgents_PreviousPsychotropicMedicationMasterId",
                schema: "pat",
                table: "TranquilizersOrAntiAnxietyAgents",
                column: "PreviousPsychotropicMedicationMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentFocus_ProgressNoteId",
                schema: "prog",
                table: "TreatmentFocus",
                column: "ProgressNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentGoal_ProgressNoteId",
                schema: "prog",
                table: "TreatmentGoal",
                column: "ProgressNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentPlan_ClientId",
                schema: "prog",
                table: "TreatmentPlan",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_UsersToRoles_RoleId",
                schema: "org",
                table: "UsersToRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UsersToRoles_UserId",
                schema: "org",
                table: "UsersToRoles",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AddonPaymentInfo",
                schema: "pay");

            migrationBuilder.DropTable(
                name: "ADHDOrPsychostimulants",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "AdjustmentsForClaim",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "AppointmentTypeInfo",
                schema: "org");

            migrationBuilder.DropTable(
                name: "AttendeeDetails",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "AuditLogColumn",
                schema: "org");

            migrationBuilder.DropTable(
                name: "AuditlogInfo",
                schema: "org");

            migrationBuilder.DropTable(
                name: "AuditLogs",
                schema: "org");

            migrationBuilder.DropTable(
                name: "Benefits",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "CalenderSelectedProviders",
                schema: "org");

            migrationBuilder.DropTable(
                name: "CardInfo",
                schema: "pay");

            migrationBuilder.DropTable(
                name: "ChargeInfo",
                schema: "pay");

            migrationBuilder.DropTable(
                name: "ChatConnectedUser",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "ClaimResponse",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "ClaimResponseMessage",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "ClaimServiceLinePaymentDetails",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "ClaimSubmittedServiceLines",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "ClaimUploadResponse",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "ClientCardInfo",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "ClientDocuments",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "ClientEmergencyContacts",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "ClientInfoLog",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "ClientMailingAddress",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "ClientTreatmentDocumentDetails",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "CognitiveEnhancers",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "CommonAntidepressants",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "Consents",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "CustomerInfo",
                schema: "pay");

            migrationBuilder.DropTable(
                name: "DevelopmentalHistory",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "DischargeNote",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "EducationalWorkHistory",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "EmargencyContactNotification",
                schema: "org");

            migrationBuilder.DropTable(
                name: "ERAAdjustments",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "ERAResponse",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ErrorLogs",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "FamilyPsychiatricHistory",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "FieldSetup",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "FormSections",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "GroupSessionInvitations",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "HistoryOfAbuse",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "HistoryOfPresentIllness",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "InsuranceCompanies",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "InterventionFields",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "Interventions",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "Labs",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "LateCancellation",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "LessCommonAntidepressants",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "LoginInfo",
                schema: "org");

            migrationBuilder.DropTable(
                name: "Macro",
                schema: "org");

            migrationBuilder.DropTable(
                name: "MasterActionPermission",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterAdjustmentGroupCode",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterCardType",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterCity",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterColors",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterDegree",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterDiagnosisCode",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterDiagnosisDisease",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "MasterDiagnosisPlan",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "MasterDiagnosisStatus",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "MasterDocumentType",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterEthinicity",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterGender",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterGenderExpression",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterICDCode",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterIllnessAndSymptoms",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "MasterLabsTestType",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "MasterLanguage",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterLateCancellationPlan",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "MasterLocations",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterMaritalStatus",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterModality",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "MasterModifiers",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterModuleType",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterPayRollgroups",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterPlaceOfService",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterPrescribeClinician",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterPronouns",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterPsychotherapy",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "MasterRace",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterRecurringSchedule",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterReferalSource",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterRelationship",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterRoles",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterScreeningToolQuestions",
                schema: "org");

            migrationBuilder.DropTable(
                name: "MasterScreeningType",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterScreenPermission",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterServices",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterSpecialitys",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterSuffix",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterTerminationReason",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "MasterTimeZone",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MasterWeekDays",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MedicalHistory",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "MedicationOrAssistedTreatments",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "MentalExamination",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "MentalType",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "MessageDocuments",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MessageRecepient",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MiscellaneousNote",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "MoodStabilizersAntipsychotics",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "MoodStabilizersOrAnticonvulsants",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "NotesForClaim",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "OpenTokSettings",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "OrgFacilitySetupLocations",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgFacilitySetupPayToAddress",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgGuardianDetails",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgMemberAvailability",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgMemberContactInfo",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgMemberContactInfoLocation",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgMemberEducationAndCred",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgMembersDetails",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgMembersDocuments",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgMembersServices",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgMembersSpeciality",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgPracticeAssignment",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgReferralSource",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgThirdPartyConfiguration",
                schema: "org");

            migrationBuilder.DropTable(
                name: "Others",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "OtherSocialHistory",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "OtherSubstancesAbuseHistory",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "PatientAppointmentHistory",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "PatientEncounter",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "PaymentInfo",
                schema: "pay");

            migrationBuilder.DropTable(
                name: "Permissions",
                schema: "org");

            migrationBuilder.DropTable(
                name: "Procedure",
                schema: "org");

            migrationBuilder.DropTable(
                name: "ProgressNoteAddendum",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "ProgressNoteAllergy",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "ProgressNoteDiagnosis",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "ProgressNoteMedication",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "PsychiatricEvaluationTable",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "PsychiatricHistory",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "PsychiatricProgressNote",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "Psychotherapy",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "RecordingDetails",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "RelationShipHistory",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "ReleaseOfInformationInfo",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "ReviewOfSystems",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "ReviewOfSystemsFields",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "ReviewOfSystemsSection",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "ScreeningToolAnswers",
                schema: "org");

            migrationBuilder.DropTable(
                name: "ScreeningToolInfo",
                schema: "org");

            migrationBuilder.DropTable(
                name: "Sedatives",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "SitePreference",
                schema: "org");

            migrationBuilder.DropTable(
                name: "SubmittedClaimInsuranceInfo",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "SuicideAndPrevention",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "SuicidePreventionFields",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "SuicidePreventionSection",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "SupportTicket",
                schema: "spt");

            migrationBuilder.DropTable(
                name: "SupportTicketActivity",
                schema: "spt");

            migrationBuilder.DropTable(
                name: "SupportTicketCommentDocument",
                schema: "spt");

            migrationBuilder.DropTable(
                name: "SupportTicketComments",
                schema: "spt");

            migrationBuilder.DropTable(
                name: "SupportTicketContactPersonDetails",
                schema: "spt");

            migrationBuilder.DropTable(
                name: "SupportTicketDocument",
                schema: "spt");

            migrationBuilder.DropTable(
                name: "TelehealthSessionDetails",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "TelehealthTokenDetails",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "TelephoneEncounterNote",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "TherapyIntakeNotes",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "TherapyProgressNotes",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "tmptables",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "TranquilizersOrAntiAnxietyAgents",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "TreatmentFocus",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "TreatmentGoal",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "TreatmentPlan",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "UpdateHistory",
                schema: "org");

            migrationBuilder.DropTable(
                name: "UserPasswordHistory",
                schema: "org");

            migrationBuilder.DropTable(
                name: "UsersToRoles",
                schema: "org");

            migrationBuilder.DropTable(
                name: "AuditLogTable",
                schema: "org");

            migrationBuilder.DropTable(
                name: "EligibilityCheck",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "CalendarTrackRecords",
                schema: "org");

            migrationBuilder.DropTable(
                name: "MasterPaymentTypes",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "ClientTreatmentDocument",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "PatientEmergencyContact",
                schema: "org");

            migrationBuilder.DropTable(
                name: "ERACharge",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "MasterState",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "ExaminationType",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "Message",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "OrgFacilitiesSetupInfo",
                schema: "org");

            migrationBuilder.DropTable(
                name: "OrgMemberUser",
                schema: "org");

            migrationBuilder.DropTable(
                name: "SubstanceAbuseHistory",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "PatientAppointment",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "ClientContactInfo",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "MasterAppointmentType",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "ClaimServiceLine",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "Assessment",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "MeetingDetails",
                schema: "cms");

            migrationBuilder.DropTable(
                name: "ClaimInsuranceInfo",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "SubmittedClaims",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "PreviousPsychotropicMedicationMaster",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "prog",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "Roles",
                schema: "org");

            migrationBuilder.DropTable(
                name: "User",
                schema: "org");

            migrationBuilder.DropTable(
                name: "ERAClaim",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "MasterCountries",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "MentalStatusExamination",
                schema: "prog");

            migrationBuilder.DropTable(
                name: "BatchClaims",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "Claims",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "ClientAppointments",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "RecurringAppointment",
                schema: "org");

            migrationBuilder.DropTable(
                name: "PaymentDetails",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "ClearingHouse",
                schema: "clm");

            migrationBuilder.DropTable(
                name: "ClientAddressContactInfo",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "ClientInsuranceAndSubscriberInfo",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "MasterClaimStatus",
                schema: "mst");

            migrationBuilder.DropTable(
                name: "OrgMemberInfo",
                schema: "org");

            migrationBuilder.DropTable(
                name: "ClientInsurancesInfo",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "OrgInsuredPersonDetails",
                schema: "org");

            migrationBuilder.DropTable(
                name: "ClientCreditCardInfo",
                schema: "pat");

            migrationBuilder.DropTable(
                name: "ClientInfo",
                schema: "pat");
        }
    }
}
