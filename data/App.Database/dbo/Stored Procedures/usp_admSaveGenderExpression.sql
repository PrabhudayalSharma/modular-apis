/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveGenderExpression] (
    @GenderExpressionId INT = 0
    , @GenderExpressionName NVARCHAR(MAX) = ''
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
    SELECT @GenderExpressionId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@GenderExpressionId, 0)
            END;

    SELECT @GenderExpressionName = LTRIM(RTRIM(ISNULL(@GenderExpressionName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @GenderExpressionName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Gender Expression should not be empty.' [Message]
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
            FROM [mst].[MasterGenderExpression] t
            WHERE t.[GenderExpressionName] = @GenderExpressionName
                AND t.[GenderExpressionId] <> @GenderExpressionId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Gender Expression already exists.' [Message]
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
            FROM [mst].[MasterGenderExpression] t
            WHERE t.[GenderExpressionId] = @GenderExpressionId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Gender Expression does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterGenderExpression] (
            [GenderExpressionName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @GenderExpressionName [GenderExpressionName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @GenderExpressionId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Gender Expression saved successfully.' [Message]
            , 200 [StatusCode]
            , @GenderExpressionId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[GenderExpressionName] = @GenderExpressionName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterGenderExpression] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[GenderExpressionId] = @GenderExpressionId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Gender Expression updated successfully.' [Message]
            , 200 [StatusCode]
            , @GenderExpressionId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterGenderExpression] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[GenderExpressionId] = @GenderExpressionId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Gender Expression deleted successfully.' [Message]
            , 200 [StatusCode]
            , @GenderExpressionId [Data];
    END
END