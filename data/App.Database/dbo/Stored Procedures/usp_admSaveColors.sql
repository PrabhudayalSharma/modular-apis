/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveColors] (
    @ColorId INT = 0
    , @ColorCode NVARCHAR(MAX) = ''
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
    SELECT @ColorId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@ColorId, 0)
            END;

    SELECT @ColorCode = LTRIM(RTRIM(ISNULL(@ColorCode, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @ColorCode = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Colors should not be empty.' [Message]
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
            FROM [mst].[MasterColors] t
            WHERE t.[ColorCode] = @ColorCode
                AND t.[ColorId] <> @ColorId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Colors already exists.' [Message]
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
            FROM [mst].[MasterColors] t
            WHERE t.[ColorId] = @ColorId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Colors does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterColors] (
            [ColorCode]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @ColorCode [ColorCode]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @ColorId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Colors saved successfully.' [Message]
            , 200 [StatusCode]
            , @ColorId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[ColorCode] = @ColorCode
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterColors] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[ColorId] = @ColorId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Colors updated successfully.' [Message]
            , 200 [StatusCode]
            , @ColorId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterColors] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[ColorId] = @ColorId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Colors deleted successfully.' [Message]
            , 200 [StatusCode]
            , @ColorId [Data];
    END
END