CREATE PROCEDURE [dbo].[usp_progSaveInterventionFields] (
    @InterventionFieldId int = 0
    , @FieldName varchar(MAX) = ''
    , @FieldCode varchar(MAX) = ''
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
    SELECT @InterventionFieldId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@InterventionFieldId, 0)
            END;

    -- In Update/Delete mode checking existance of records
    IF @Action IN (
            'U'
            , 'D'
            )
        AND NOT EXISTS (
            SELECT TOP 1 1
            FROM [prog].[InterventionFields] t
            WHERE t.[InterventionFieldId] = @InterventionFieldId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Intervention Fields does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [prog].[InterventionFields] (
            [FieldName]
            , [FieldCode]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @FieldName [FieldName]
            , @FieldCode [FieldCode]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @InterventionFieldId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Intervention Fields saved successfully.' [Message]
            , 200 [StatusCode]
            , @InterventionFieldId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[FieldName] = @FieldName
            , t.[FieldCode] = @FieldCode
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [prog].[InterventionFields] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[InterventionFieldId] = @InterventionFieldId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Intervention Fields updated successfully.' [Message]
            , 200 [StatusCode]
            , @InterventionFieldId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [prog].[InterventionFields] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[InterventionFieldId] = @InterventionFieldId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Intervention Fields deleted successfully.' [Message]
            , 200 [StatusCode]
            , @InterventionFieldId [Data];
    END
END