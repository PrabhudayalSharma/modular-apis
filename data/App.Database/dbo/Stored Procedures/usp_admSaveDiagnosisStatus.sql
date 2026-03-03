/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveDiagnosisStatus] (
    @DiagnosisStatusId INT = 0
    , @DiagnosisStatusName NVARCHAR(MAX) = ''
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
    SELECT @DiagnosisStatusId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@DiagnosisStatusId, 0)
            END;

    SELECT @DiagnosisStatusName = LTRIM(RTRIM(ISNULL(@DiagnosisStatusName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @DiagnosisStatusName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Diagnosis Status should not be empty.' [Message]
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
            FROM [prog].[MasterDiagnosisStatus] t
            WHERE t.[DiagnosisStatusName] = @DiagnosisStatusName
                AND t.[DiagnosisStatusId] <> @DiagnosisStatusId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Diagnosis Status already exists.' [Message]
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
            FROM [prog].[MasterDiagnosisStatus] t
            WHERE t.[DiagnosisStatusId] = @DiagnosisStatusId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Diagnosis Status does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [prog].[MasterDiagnosisStatus] (
            [DiagnosisStatusName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @DiagnosisStatusName [DiagnosisStatusName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @DiagnosisStatusId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Diagnosis Status saved successfully.' [Message]
            , 200 [StatusCode]
            , @DiagnosisStatusId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[DiagnosisStatusName] = @DiagnosisStatusName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [prog].[MasterDiagnosisStatus] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[DiagnosisStatusId] = @DiagnosisStatusId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Diagnosis Status updated successfully.' [Message]
            , 200 [StatusCode]
            , @DiagnosisStatusId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [prog].[MasterDiagnosisStatus] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[DiagnosisStatusId] = @DiagnosisStatusId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Diagnosis Status deleted successfully.' [Message]
            , 200 [StatusCode]
            , @DiagnosisStatusId [Data];
    END
END