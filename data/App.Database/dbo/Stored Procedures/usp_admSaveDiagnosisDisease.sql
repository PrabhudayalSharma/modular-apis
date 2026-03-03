/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveDiagnosisDisease] (
    @DiagnosisDiseaseId INT = 0
    , @DiagnosisDiseaseName NVARCHAR(MAX) = ''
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
    SELECT @DiagnosisDiseaseId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@DiagnosisDiseaseId, 0)
            END;

    SELECT @DiagnosisDiseaseName = LTRIM(RTRIM(ISNULL(@DiagnosisDiseaseName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @DiagnosisDiseaseName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Diagnosis Disease should not be empty.' [Message]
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
            FROM [prog].[MasterDiagnosisDisease] t
            WHERE t.[DiagnosisDiseaseName] = @DiagnosisDiseaseName
                AND t.[DiagnosisDiseaseId] <> @DiagnosisDiseaseId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Diagnosis Disease already exists.' [Message]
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
            FROM [prog].[MasterDiagnosisDisease] t
            WHERE t.[DiagnosisDiseaseId] = @DiagnosisDiseaseId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Diagnosis Disease does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [prog].[MasterDiagnosisDisease] (
            [DiagnosisDiseaseName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @DiagnosisDiseaseName [DiagnosisDiseaseName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @DiagnosisDiseaseId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Diagnosis Disease saved successfully.' [Message]
            , 200 [StatusCode]
            , @DiagnosisDiseaseId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[DiagnosisDiseaseName] = @DiagnosisDiseaseName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [prog].[MasterDiagnosisDisease] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[DiagnosisDiseaseId] = @DiagnosisDiseaseId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Diagnosis Disease updated successfully.' [Message]
            , 200 [StatusCode]
            , @DiagnosisDiseaseId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [prog].[MasterDiagnosisDisease] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[DiagnosisDiseaseId] = @DiagnosisDiseaseId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Diagnosis Disease deleted successfully.' [Message]
            , 200 [StatusCode]
            , @DiagnosisDiseaseId [Data];
    END
END