/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveTerminationReason] (
    @TerminationReasonId INT = 0
    , @TerminationReasonName NVARCHAR(MAX) = ''
    , @UserId INT = 0
    , @IpAddress NVARCHAR(500) = ''
    , @Action NVARCHAR(5) = 'A'
    )
AS
BEGIN
    -- Validating actions
    IF @Action NOT IN (
            'A'
            , 'U'
            , 'D'
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Invalid operation requested.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    -- In add mode ignoring primary key value
    SELECT @TerminationReasonId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@TerminationReasonId, 0)
            END;

    SELECT @TerminationReasonName = LTRIM(RTRIM(ISNULL(@TerminationReasonName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @TerminationReasonName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Termination Reason should not be empty.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    -- In Add/Update mode validating duplicacy
    IF @Action IN (
            'A'
            , 'U'
            )
        AND EXISTS (
            SELECT TOP 1 1
            FROM [prog].[MasterTerminationReason] t
            WHERE t.[TerminationReasonName] = @TerminationReasonName
                AND t.[TerminationReasonId] <> @TerminationReasonId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Termination Reason already exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    -- In Update/Delete mode checking existance of records
    IF @Action IN (
            'U'
            , 'D'
            )
        AND NOT EXISTS (
            SELECT TOP 1 1
            FROM [prog].[MasterTerminationReason] t
            WHERE t.[TerminationReasonId] = @TerminationReasonId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Termination Reason does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [prog].[MasterTerminationReason] (
            [TerminationReasonName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @TerminationReasonName [TerminationReasonName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @TerminationReasonId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Termination Reason saved successfully.' [Message]
            , 200 [StatusCode]
            , @TerminationReasonId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[TerminationReasonName] = @TerminationReasonName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [prog].[MasterTerminationReason] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[TerminationReasonId] = @TerminationReasonId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Termination Reason updated successfully.' [Message]
            , 200 [StatusCode]
            , @TerminationReasonId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [prog].[MasterTerminationReason] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[TerminationReasonId] = @TerminationReasonId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Termination Reason deleted successfully.' [Message]
            , 200 [StatusCode]
            , @TerminationReasonId [Data];
    END
END