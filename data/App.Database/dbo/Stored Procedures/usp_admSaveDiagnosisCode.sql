/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveDiagnosisCode] (
    @DiagnosisCodeId INT = 0
    , @DiagnosisCode NVARCHAR(MAX) = ''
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
    SELECT @DiagnosisCodeId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@DiagnosisCodeId, 0)
            END;

    SELECT @DiagnosisCode = LTRIM(RTRIM(ISNULL(@DiagnosisCode, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @DiagnosisCode = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Diagnosis Code should not be empty.' [Message]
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
            FROM [mst].[MasterDiagnosisCode] t
            WHERE t.[DiagnosisCode] = @DiagnosisCode
                AND t.[DiagnosisCodeId] <> @DiagnosisCodeId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Diagnosis Code already exists.' [Message]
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
            FROM [mst].[MasterDiagnosisCode] t
            WHERE t.[DiagnosisCodeId] = @DiagnosisCodeId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Diagnosis Code does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterDiagnosisCode] (
            [DiagnosisCode]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @DiagnosisCode [DiagnosisCode]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @DiagnosisCodeId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Diagnosis Code saved successfully.' [Message]
            , 200 [StatusCode]
            , @DiagnosisCodeId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[DiagnosisCode] = @DiagnosisCode
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterDiagnosisCode] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[DiagnosisCodeId] = @DiagnosisCodeId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Diagnosis Code updated successfully.' [Message]
            , 200 [StatusCode]
            , @DiagnosisCodeId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterDiagnosisCode] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[DiagnosisCodeId] = @DiagnosisCodeId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Diagnosis Code deleted successfully.' [Message]
            , 200 [StatusCode]
            , @DiagnosisCodeId [Data];
    END
END