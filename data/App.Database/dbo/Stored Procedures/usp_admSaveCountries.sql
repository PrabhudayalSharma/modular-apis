/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveCountries] (
    @CountryID INT = 0
    , @CountryName NVARCHAR(MAX) = ''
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
    SELECT @CountryID = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@CountryID, 0)
            END;

    SELECT @CountryName = LTRIM(RTRIM(ISNULL(@CountryName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @CountryName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Countries should not be empty.' [Message]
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
            FROM [mst].[MasterCountries] t
            WHERE t.[CountryName] = @CountryName
                AND t.[CountryID] <> @CountryID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Countries already exists.' [Message]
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
            FROM [mst].[MasterCountries] t
            WHERE t.[CountryID] = @CountryID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Countries does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterCountries] (
            [CountryName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @CountryName [CountryName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @CountryID = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Countries saved successfully.' [Message]
            , 200 [StatusCode]
            , @CountryID [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[CountryName] = @CountryName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterCountries] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[CountryID] = @CountryID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Countries updated successfully.' [Message]
            , 200 [StatusCode]
            , @CountryID [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterCountries] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[CountryID] = @CountryID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Countries deleted successfully.' [Message]
            , 200 [StatusCode]
            , @CountryID [Data];
    END
END