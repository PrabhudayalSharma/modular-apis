/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveLocations] (
    @LocationID INT = 0
    , @LocationName NVARCHAR(MAX) = ''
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
    SELECT @LocationID = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@LocationID, 0)
            END;

    SELECT @LocationName = LTRIM(RTRIM(ISNULL(@LocationName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @LocationName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Locations should not be empty.' [Message]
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
            FROM [mst].[MasterLocations] t
            WHERE t.[LocationName] = @LocationName
                AND t.[LocationID] <> @LocationID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Locations already exists.' [Message]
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
            FROM [mst].[MasterLocations] t
            WHERE t.[LocationID] = @LocationID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Locations does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterLocations] (
            [LocationName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @LocationName [LocationName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @LocationID = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Locations saved successfully.' [Message]
            , 200 [StatusCode]
            , @LocationID [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[LocationName] = @LocationName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterLocations] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[LocationID] = @LocationID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Locations updated successfully.' [Message]
            , 200 [StatusCode]
            , @LocationID [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterLocations] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[LocationID] = @LocationID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Locations deleted successfully.' [Message]
            , 200 [StatusCode]
            , @LocationID [Data];
    END
END