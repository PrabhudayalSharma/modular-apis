CREATE PROCEDURE [dbo].[usp_progSaveIllnessAndSymptoms] (
    @IllnessAndSymptomsId int = 0
    , @IllnessType varchar(MAX) = ''
    , @Symptoms varchar(MAX) = ''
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
    SELECT @IllnessAndSymptomsId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@IllnessAndSymptomsId, 0)
            END;

    -- In Update/Delete mode checking existance of records
    IF @Action IN (
            'U'
            , 'D'
            )
        AND NOT EXISTS (
            SELECT TOP 1 1
            FROM [prog].[MasterIllnessAndSymptoms] t
            WHERE t.[IllnessAndSymptomsId] = @IllnessAndSymptomsId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Illness And Symptoms does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [prog].[MasterIllnessAndSymptoms] (
            [IllnessType]
            , [Symptoms]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @IllnessType [IllnessType]
            , @Symptoms [Symptoms]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @IllnessAndSymptomsId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Illness And Symptoms saved successfully.' [Message]
            , 200 [StatusCode]
            , @IllnessAndSymptomsId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[IllnessType] = @IllnessType
            , t.[Symptoms] = @Symptoms
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [prog].[MasterIllnessAndSymptoms] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[IllnessAndSymptomsId] = @IllnessAndSymptomsId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Illness And Symptoms updated successfully.' [Message]
            , 200 [StatusCode]
            , @IllnessAndSymptomsId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [prog].[MasterIllnessAndSymptoms] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[IllnessAndSymptomsId] = @IllnessAndSymptomsId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Illness And Symptoms deleted successfully.' [Message]
            , 200 [StatusCode]
            , @IllnessAndSymptomsId [Data];
    END
END