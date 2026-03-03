/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveRace] (
    @RaceId INT = 0
    , @RaceName NVARCHAR(MAX) = ''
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
    SELECT @RaceId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@RaceId, 0)
            END;

    SELECT @RaceName = LTRIM(RTRIM(ISNULL(@RaceName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @RaceName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Race should not be empty.' [Message]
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
            FROM [mst].[MasterRace] t
            WHERE t.[RaceName] = @RaceName
                AND t.[RaceId] <> @RaceId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Race already exists.' [Message]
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
            FROM [mst].[MasterRace] t
            WHERE t.[RaceId] = @RaceId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Race does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterRace] (
            [RaceName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @RaceName [RaceName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @RaceId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Race saved successfully.' [Message]
            , 200 [StatusCode]
            , @RaceId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[RaceName] = @RaceName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterRace] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[RaceId] = @RaceId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Race updated successfully.' [Message]
            , 200 [StatusCode]
            , @RaceId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterRace] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[RaceId] = @RaceId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Race deleted successfully.' [Message]
            , 200 [StatusCode]
            , @RaceId [Data];
    END
END