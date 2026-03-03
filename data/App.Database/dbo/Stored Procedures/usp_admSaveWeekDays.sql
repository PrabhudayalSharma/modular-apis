/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveWeekDays] (
    @MasterWeekDaysId INT = 0
    , @WeekDayName NVARCHAR(MAX) = ''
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
    SELECT @MasterWeekDaysId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@MasterWeekDaysId, 0)
            END;

    SELECT @WeekDayName = LTRIM(RTRIM(ISNULL(@WeekDayName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @WeekDayName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Week Days should not be empty.' [Message]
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
            FROM [mst].[MasterWeekDays] t
            WHERE t.[WeekDayName] = @WeekDayName
                AND t.[MasterWeekDaysId] <> @MasterWeekDaysId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Week Days already exists.' [Message]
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
            FROM [mst].[MasterWeekDays] t
            WHERE t.[MasterWeekDaysId] = @MasterWeekDaysId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Week Days does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterWeekDays] (
            [WeekDayName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @WeekDayName [WeekDayName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @MasterWeekDaysId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Week Days saved successfully.' [Message]
            , 200 [StatusCode]
            , @MasterWeekDaysId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[WeekDayName] = @WeekDayName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterWeekDays] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[MasterWeekDaysId] = @MasterWeekDaysId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Week Days updated successfully.' [Message]
            , 200 [StatusCode]
            , @MasterWeekDaysId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterWeekDays] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[MasterWeekDaysId] = @MasterWeekDaysId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Week Days deleted successfully.' [Message]
            , 200 [StatusCode]
            , @MasterWeekDaysId [Data];
    END
END