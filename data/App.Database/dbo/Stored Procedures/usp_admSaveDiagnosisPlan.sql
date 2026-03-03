/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveDiagnosisPlan] (
    @DiagnosisPlanId INT = 0
    , @DiagnosisPlanName NVARCHAR(MAX) = ''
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
    SELECT @DiagnosisPlanId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@DiagnosisPlanId, 0)
            END;

    SELECT @DiagnosisPlanName = LTRIM(RTRIM(ISNULL(@DiagnosisPlanName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @DiagnosisPlanName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Diagnosis Plan should not be empty.' [Message]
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
            FROM [prog].[MasterDiagnosisPlan] t
            WHERE t.[DiagnosisPlanName] = @DiagnosisPlanName
                AND t.[DiagnosisPlanId] <> @DiagnosisPlanId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Diagnosis Plan already exists.' [Message]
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
            FROM [prog].[MasterDiagnosisPlan] t
            WHERE t.[DiagnosisPlanId] = @DiagnosisPlanId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Diagnosis Plan does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [prog].[MasterDiagnosisPlan] (
            [DiagnosisPlanName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @DiagnosisPlanName [DiagnosisPlanName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @DiagnosisPlanId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Diagnosis Plan saved successfully.' [Message]
            , 200 [StatusCode]
            , @DiagnosisPlanId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[DiagnosisPlanName] = @DiagnosisPlanName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [prog].[MasterDiagnosisPlan] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[DiagnosisPlanId] = @DiagnosisPlanId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Diagnosis Plan updated successfully.' [Message]
            , 200 [StatusCode]
            , @DiagnosisPlanId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [prog].[MasterDiagnosisPlan] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[DiagnosisPlanId] = @DiagnosisPlanId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Diagnosis Plan deleted successfully.' [Message]
            , 200 [StatusCode]
            , @DiagnosisPlanId [Data];
    END
END