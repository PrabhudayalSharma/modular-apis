/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSavePronouns] (
    @PronounsId INT = 0
    , @PronounsName NVARCHAR(MAX) = ''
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
    SELECT @PronounsId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@PronounsId, 0)
            END;

    SELECT @PronounsName = LTRIM(RTRIM(ISNULL(@PronounsName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @PronounsName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Pronouns should not be empty.' [Message]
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
            FROM [mst].[MasterPronouns] t
            WHERE t.[PronounsName] = @PronounsName
                AND t.[PronounsId] <> @PronounsId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Pronouns already exists.' [Message]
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
            FROM [mst].[MasterPronouns] t
            WHERE t.[PronounsId] = @PronounsId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Pronouns does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterPronouns] (
            [PronounsName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @PronounsName [PronounsName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @PronounsId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Pronouns saved successfully.' [Message]
            , 200 [StatusCode]
            , @PronounsId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[PronounsName] = @PronounsName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterPronouns] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[PronounsId] = @PronounsId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Pronouns updated successfully.' [Message]
            , 200 [StatusCode]
            , @PronounsId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterPronouns] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[PronounsId] = @PronounsId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Pronouns deleted successfully.' [Message]
            , 200 [StatusCode]
            , @PronounsId [Data];
    END
END