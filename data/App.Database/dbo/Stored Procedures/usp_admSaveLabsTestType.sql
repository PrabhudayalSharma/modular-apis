/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveLabsTestType] (
    @TestTypeId INT = 0
    , @TestTypeName NVARCHAR(MAX) = ''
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
    SELECT @TestTypeId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@TestTypeId, 0)
            END;

    SELECT @TestTypeName = LTRIM(RTRIM(ISNULL(@TestTypeName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @TestTypeName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Labs Test Type should not be empty.' [Message]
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
            FROM [prog].[MasterLabsTestType] t
            WHERE t.[TestTypeName] = @TestTypeName
                AND t.[TestTypeId] <> @TestTypeId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Labs Test Type already exists.' [Message]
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
            FROM [prog].[MasterLabsTestType] t
            WHERE t.[TestTypeId] = @TestTypeId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Labs Test Type does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [prog].[MasterLabsTestType] (
            [TestTypeName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @TestTypeName [TestTypeName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @TestTypeId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Labs Test Type saved successfully.' [Message]
            , 200 [StatusCode]
            , @TestTypeId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[TestTypeName] = @TestTypeName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [prog].[MasterLabsTestType] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[TestTypeId] = @TestTypeId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Labs Test Type updated successfully.' [Message]
            , 200 [StatusCode]
            , @TestTypeId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [prog].[MasterLabsTestType] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[TestTypeId] = @TestTypeId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Labs Test Type deleted successfully.' [Message]
            , 200 [StatusCode]
            , @TestTypeId [Data];
    END
END