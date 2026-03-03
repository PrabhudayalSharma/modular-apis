/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveLanguage] (
    @LanguageId INT = 0
    , @LanguageName NVARCHAR(MAX) = ''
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
    SELECT @LanguageId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@LanguageId, 0)
            END;

    SELECT @LanguageName = LTRIM(RTRIM(ISNULL(@LanguageName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @LanguageName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Language should not be empty.' [Message]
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
            FROM [mst].[MasterLanguage] t
            WHERE t.[LanguageName] = @LanguageName
                AND t.[LanguageId] <> @LanguageId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Language already exists.' [Message]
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
            FROM [mst].[MasterLanguage] t
            WHERE t.[LanguageId] = @LanguageId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Language does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterLanguage] (
            [LanguageName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @LanguageName [LanguageName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @LanguageId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Language saved successfully.' [Message]
            , 200 [StatusCode]
            , @LanguageId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[LanguageName] = @LanguageName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterLanguage] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[LanguageId] = @LanguageId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Language updated successfully.' [Message]
            , 200 [StatusCode]
            , @LanguageId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterLanguage] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[LanguageId] = @LanguageId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Language deleted successfully.' [Message]
            , 200 [StatusCode]
            , @LanguageId [Data];
    END
END