/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveScreeningType] (
    @id INT = 0
    , @type_name NVARCHAR(MAX) = ''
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
    SELECT @id = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@id, 0)
            END;

    SELECT @type_name = LTRIM(RTRIM(ISNULL(@type_name, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @type_name = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Screening Type should not be empty.' [Message]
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
            FROM [mst].[MasterScreeningType] t
            WHERE t.[type_name] = @type_name
                AND t.[id] <> @id
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Screening Type already exists.' [Message]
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
            FROM [mst].[MasterScreeningType] t
            WHERE t.[id] = @id
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Screening Type does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterScreeningType] (
            [type_name]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @type_name [type_name]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @id = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Screening Type saved successfully.' [Message]
            , 200 [StatusCode]
            , @id [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[type_name] = @type_name
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterScreeningType] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[id] = @id;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Screening Type updated successfully.' [Message]
            , 200 [StatusCode]
            , @id [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterScreeningType] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[id] = @id;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Screening Type deleted successfully.' [Message]
            , 200 [StatusCode]
            , @id [Data];
    END
END