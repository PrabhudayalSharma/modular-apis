/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveSuffix] (
    @SuffixId INT = 0
    , @SuffixName NVARCHAR(MAX) = ''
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
    SELECT @SuffixId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@SuffixId, 0)
            END;

    SELECT @SuffixName = LTRIM(RTRIM(ISNULL(@SuffixName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @SuffixName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Suffix should not be empty.' [Message]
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
            FROM [mst].[MasterSuffix] t
            WHERE t.[SuffixName] = @SuffixName
                AND t.[SuffixId] <> @SuffixId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Suffix already exists.' [Message]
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
            FROM [mst].[MasterSuffix] t
            WHERE t.[SuffixId] = @SuffixId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Suffix does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterSuffix] (
            [SuffixName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @SuffixName [SuffixName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @SuffixId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Suffix saved successfully.' [Message]
            , 200 [StatusCode]
            , @SuffixId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[SuffixName] = @SuffixName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterSuffix] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[SuffixId] = @SuffixId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Suffix updated successfully.' [Message]
            , 200 [StatusCode]
            , @SuffixId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterSuffix] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[SuffixId] = @SuffixId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Suffix deleted successfully.' [Message]
            , 200 [StatusCode]
            , @SuffixId [Data];
    END
END