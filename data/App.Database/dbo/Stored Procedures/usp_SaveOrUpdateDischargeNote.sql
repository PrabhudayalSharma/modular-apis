
CREATE   PROCEDURE [dbo].[usp_SaveOrUpdateDischargeNote]
    -- Progress Notes Parameters
    @ProgressNotesId INT = 0,
    @ProgressNotesTitle NVARCHAR(MAX),
    @ProgressNotesDescription NVARCHAR(MAX),
    @ProgressNoteTypeId INT,
    @ClientId INT,
    @ProviderId INT = NULL,
    @CPTCode NVARCHAR(50) = '',
    @Status NVARCHAR(50) = '',
    @AppointmentId INT,
    @RecurringAppointmentId INT = NULL,
    @AppointmentDate DATETIME = NULL,
    @FileUrl NVARCHAR(255) = '',
    @OrganizationId INT,
    @SignOn DATETIME = NULL,
    @RevisitId INT = NULL,
    @CoProviderId INT = NULL,
    @CoSignOn DATETIME = NULL,
    @IsCoSign BIT = 0,
    @RejectionReason NVARCHAR(MAX) = '',
    @SignByType INT = NULL,
    @VersionId INT = NULL,
    -- Discharge Note Parameters
    @DischargeNoteId INT,
    @StaffId INT,
    @ChiefComplaint NVARCHAR(MAX),
    @DischargeDate DATETIME,
    @TerminationReasonId INT,
    @TreatmentSummary NVARCHAR(MAX),
    @AssessmentId INT,
    @Opportunities NVARCHAR(MAX),
    @Signature NVARCHAR(MAX),
    @CoSignature NVARCHAR(MAX),
    @IpAddress NVARCHAR(50),
    @UserId INT,
    @TreatmentGoalSet NVARCHAR(MAX),
    @CreatedIpAddress NVARCHAR(200)=''
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentDateTime DATETIME2 = GETUTCDATE();

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Insert or Update Progress Note
        IF (@ProgressNotesId = 0)
        BEGIN
            INSERT INTO [prog].[ProgressNotes]
                (ProgressNotesTitle, ProgressNotesDescription, ProgressNoteTypeId, ClientId, ProviderId, CPTCode, Status, CreatedBy, CreatedOn, CreatedIpAddress, AppointmentId, RecurringAppointmentId, AppointmentDate, FileUrl, OrganizationId, SignOn, RevisitId, CoProviderId, CoSignOn, IsCoSign, RejectionReason, SignByType, VersionId, IsActive, IsDeleted)
            VALUES
                (@ProgressNotesTitle, @ProgressNotesDescription, @ProgressNoteTypeId, @ClientId, @ProviderId, @CPTCode, @Status, @UserId, @CurrentDateTime, @CreatedIpAddress, @AppointmentId, @RecurringAppointmentId, @AppointmentDate, @FileUrl, @OrganizationId, @SignOn, @RevisitId, @CoProviderId, @CoSignOn, @IsCoSign, @RejectionReason, @SignByType, @VersionId, 1, 0);

            SET @ProgressNotesId = SCOPE_IDENTITY();  -- Get new ProgressNotesId
        END
        ELSE
        BEGIN
            UPDATE [prog].[ProgressNotes]
            SET 
                ProgressNotesTitle = @ProgressNotesTitle,
                ProgressNotesDescription = @ProgressNotesDescription,
                ProgressNoteTypeId = @ProgressNoteTypeId,
                ClientId = @ClientId,
                ProviderId = @ProviderId,
                CPTCode = @CPTCode,
                Status = @Status,
                LastModifiedBy = @UserId,
                LastModifiedOn = @CurrentDateTime,
                LastModifiedIpAddress = @IpAddress,
                AppointmentId = @AppointmentId,
                RecurringAppointmentId = @RecurringAppointmentId,
                AppointmentDate = @AppointmentDate,
                FileUrl = @FileUrl,
                OrganizationId = @OrganizationId,
                SignOn = @SignOn,
                RevisitId = @RevisitId,
                CoProviderId = @CoProviderId,
                CoSignOn = @CoSignOn,
                IsCoSign = @IsCoSign,
                RejectionReason = @RejectionReason,
                SignByType = @SignByType,
                VersionId = @VersionId,
                IsActive = 1,
                IsDeleted = 0
            WHERE ProgressNotesId = @ProgressNotesId;
        END

        -- Insert or Update Discharge Note
        IF (@DischargeNoteId = 0)
        BEGIN
            INSERT INTO [prog].[DischargeNote]
                (OrganizationId, ClientId, StaffId, AppointmentId, ChiefComplaint, DischargeDate,
                 TerminationReasonId, TreatmentSummary, AssessmentId, Opportunities, Signature,
                 CreatedBy, CreatedOn, CreatedIpAddress, IsActive, IsDeleted, ProgressNotesId, CoSignature)
            VALUES
                (@OrganizationId, @ClientId, @StaffId, @AppointmentId, @ChiefComplaint, @DischargeDate,
                 @TerminationReasonId, @TreatmentSummary, @AssessmentId, @Opportunities, @Signature,
                 @UserId, @CurrentDateTime, @CreatedIpAddress, 1, 0, @ProgressNotesId, @CoSignature);

            SELECT SCOPE_IDENTITY() AS DischargeNoteId;
        END
        ELSE
        BEGIN
            UPDATE [prog].[DischargeNote]
            SET 
                OrganizationId = @OrganizationId,
                ClientId = @ClientId,
                StaffId = @StaffId,
                AppointmentId = @AppointmentId,
                ChiefComplaint = @ChiefComplaint,
                DischargeDate = @DischargeDate,
                TerminationReasonId = @TerminationReasonId,
                TreatmentSummary = @TreatmentSummary,
                AssessmentId = @AssessmentId,
                Opportunities = @Opportunities,
                Signature = @Signature,
                LastModifiedBy = @UserId,
                LastModifiedOn = @CurrentDateTime,
                LastModifiedIpAddress = @IpAddress,
                IsActive = 1,
                IsDeleted = 0,
                ProgressNotesId = @ProgressNotesId,
                CoSignature = @CoSignature
            WHERE DischargeNoteId = @DischargeNoteId;

            SELECT @DischargeNoteId AS DischargeNoteId;
        END

		-- If TreatmentGoalSet JSON data is provided, parse and insert into TreatmentGoal table
        IF (@TreatmentGoalSet IS NOT NULL AND @TreatmentGoalSet <> '')
        BEGIN
            DECLARE @AgencyMemberId INT, @ProgressNoteId INT;

            -- Parse JSON to get ClientId, AgencyMemberId, and ProgressNoteId
            SELECT 
                @ClientId = JSON_VALUE(@TreatmentGoalSet, '$.ClientId'),
                @AgencyMemberId = JSON_VALUE(@TreatmentGoalSet, '$.AgencyMemberId'),
                @ProgressNoteId = JSON_VALUE(@TreatmentGoalSet, '$.ProgressNoteId');
            
            -- Parse JSON array of TreatmentGoalSets and insert each entry
            INSERT INTO [prog].[TreatmentGoal]
            (
                TreatmentGoalSet,
                Interventions,
                ProgressEvaluation,
                ClientId,
                OrgMemberId,
                CreatedBy,
                CreatedOn,
                CreatedIpAddress,
                IsActive,
                IsDeleted,
                ProgressNoteId
            )
            SELECT 
                goal.TreatmentGoalSet,
                goal.Interventions,
                goal.ProgressEvaluation,
                @ClientId,
                @AgencyMemberId,
                @UserId,             -- assuming @UserId is defined in your SP
                @CurrentDateTime,
                @CreatedIpAddress,
                1,                   -- IsActive
                0,                   -- IsDeleted
                @ProgressNoteId
            FROM OPENJSON(@TreatmentGoalSet, '$.TreatmentGoalSets')
            WITH (
                TreatmentGoalSet NVARCHAR(MAX) '$.TreatmentGoalSet',
                Interventions NVARCHAR(MAX) '$.Interventions',
                ProgressEvaluation NVARCHAR(MAX) '$.ProgressEvaluation'
            ) AS goal;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SELECT CAST(0 AS BIT) AS IsSuccess,
               'Something went wrong. Request cannot be processed.' AS [Message],
               ERROR_MESSAGE() AS ErrorDetail, 
               CAST(0 AS INT) AS Data;

        INSERT INTO dbo.ErrorLogs
        (
            status_code, error_description, inner_exception, error_time, 
            source, created_datetime, created_by
        )
        VALUES
        (
            ERROR_NUMBER(), ERROR_MESSAGE(), 'Error Line ' + CAST(ERROR_LINE() AS NVARCHAR(100)), 
            @CurrentDateTime, ERROR_PROCEDURE(), @CurrentDateTime, @UserId
        );
    END CATCH
END