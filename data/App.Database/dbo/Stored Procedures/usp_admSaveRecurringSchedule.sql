/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveRecurringSchedule] (
    @RecurringScheduleId INT = 0
    , @RecurringScheduleName NVARCHAR(MAX) = ''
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
    SELECT @RecurringScheduleId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@RecurringScheduleId, 0)
            END;

    SELECT @RecurringScheduleName = LTRIM(RTRIM(ISNULL(@RecurringScheduleName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @RecurringScheduleName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Recurring Schedule should not be empty.' [Message]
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
            FROM [mst].[MasterRecurringSchedule] t
            WHERE t.[RecurringScheduleName] = @RecurringScheduleName
                AND t.[RecurringScheduleId] <> @RecurringScheduleId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Recurring Schedule already exists.' [Message]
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
            FROM [mst].[MasterRecurringSchedule] t
            WHERE t.[RecurringScheduleId] = @RecurringScheduleId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Recurring Schedule does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterRecurringSchedule] (
            [RecurringScheduleName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @RecurringScheduleName [RecurringScheduleName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @RecurringScheduleId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Recurring Schedule saved successfully.' [Message]
            , 200 [StatusCode]
            , @RecurringScheduleId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[RecurringScheduleName] = @RecurringScheduleName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterRecurringSchedule] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[RecurringScheduleId] = @RecurringScheduleId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Recurring Schedule updated successfully.' [Message]
            , 200 [StatusCode]
            , @RecurringScheduleId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterRecurringSchedule] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[RecurringScheduleId] = @RecurringScheduleId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Recurring Schedule deleted successfully.' [Message]
            , 200 [StatusCode]
            , @RecurringScheduleId [Data];
    END
END