/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveModifiers] (
    @ModifierId INT = 0
    , @ModifierName NVARCHAR(MAX) = ''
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
    SELECT @ModifierId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@ModifierId, 0)
            END;

    SELECT @ModifierName = LTRIM(RTRIM(ISNULL(@ModifierName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @ModifierName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Modifiers should not be empty.' [Message]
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
            FROM [mst].[MasterModifiers] t
            WHERE t.[ModifierName] = @ModifierName
                AND t.[ModifierId] <> @ModifierId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Modifiers already exists.' [Message]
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
            FROM [mst].[MasterModifiers] t
            WHERE t.[ModifierId] = @ModifierId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Modifiers does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterModifiers] (
            [ModifierName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @ModifierName [ModifierName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @ModifierId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Modifiers saved successfully.' [Message]
            , 200 [StatusCode]
            , @ModifierId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[ModifierName] = @ModifierName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterModifiers] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[ModifierId] = @ModifierId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Modifiers updated successfully.' [Message]
            , 200 [StatusCode]
            , @ModifierId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterModifiers] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[ModifierId] = @ModifierId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Modifiers deleted successfully.' [Message]
            , 200 [StatusCode]
            , @ModifierId [Data];
    END
END