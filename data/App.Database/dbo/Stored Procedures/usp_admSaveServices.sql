/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveServices] (
    @ServiceId INT = 0
    , @ServiceName NVARCHAR(MAX) = ''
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
    SELECT @ServiceId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@ServiceId, 0)
            END;

    SELECT @ServiceName = LTRIM(RTRIM(ISNULL(@ServiceName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @ServiceName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Services should not be empty.' [Message]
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
            FROM [mst].[MasterServices] t
            WHERE t.[ServiceName] = @ServiceName
                AND t.[ServiceId] <> @ServiceId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Services already exists.' [Message]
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
            FROM [mst].[MasterServices] t
            WHERE t.[ServiceId] = @ServiceId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Services does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterServices] (
            [ServiceName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @ServiceName [ServiceName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @ServiceId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Services saved successfully.' [Message]
            , 200 [StatusCode]
            , @ServiceId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[ServiceName] = @ServiceName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterServices] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[ServiceId] = @ServiceId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Services updated successfully.' [Message]
            , 200 [StatusCode]
            , @ServiceId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterServices] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[ServiceId] = @ServiceId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Services deleted successfully.' [Message]
            , 200 [StatusCode]
            , @ServiceId [Data];
    END
END