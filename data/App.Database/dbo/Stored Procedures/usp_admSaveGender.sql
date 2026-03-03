/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveGender] (
    @GenderId INT = 0
    , @GenderName NVARCHAR(MAX) = ''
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
    SELECT @GenderId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@GenderId, 0)
            END;

    SELECT @GenderName = LTRIM(RTRIM(ISNULL(@GenderName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @GenderName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Gender should not be empty.' [Message]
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
            FROM [mst].[MasterGender] t
            WHERE t.[GenderName] = @GenderName
                AND t.[GenderId] <> @GenderId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Gender already exists.' [Message]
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
            FROM [mst].[MasterGender] t
            WHERE t.[GenderId] = @GenderId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Gender does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterGender] (
            [GenderName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @GenderName [GenderName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @GenderId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Gender saved successfully.' [Message]
            , 200 [StatusCode]
            , @GenderId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[GenderName] = @GenderName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterGender] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[GenderId] = @GenderId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Gender updated successfully.' [Message]
            , 200 [StatusCode]
            , @GenderId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterGender] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[GenderId] = @GenderId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Gender deleted successfully.' [Message]
            , 200 [StatusCode]
            , @GenderId [Data];
    END
END