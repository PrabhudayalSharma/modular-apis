CREATE PROCEDURE [dbo].[usp_progSaveReviewOfSystemsFields] (
    @ReviewOfSystemsFieldsId int = 0
    , @FieldCode varchar(MAX) = ''
    , @FieldName varchar(MAX) = ''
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
    SELECT @ReviewOfSystemsFieldsId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@ReviewOfSystemsFieldsId, 0)
            END;

    -- In Update/Delete mode checking existance of records
    IF @Action IN (
            'U'
            , 'D'
            )
        AND NOT EXISTS (
            SELECT TOP 1 1
            FROM [prog].[ReviewOfSystemsFields] t
            WHERE t.[ReviewOfSystemsFieldsId] = @ReviewOfSystemsFieldsId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Review Of Systems Fields does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [prog].[ReviewOfSystemsFields] (
            [FieldCode]
            , [FieldName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @FieldCode [FieldCode]
            , @FieldName [FieldName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @ReviewOfSystemsFieldsId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Review Of Systems Fields saved successfully.' [Message]
            , 200 [StatusCode]
            , @ReviewOfSystemsFieldsId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[FieldCode] = @FieldCode
            , t.[FieldName] = @FieldName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [prog].[ReviewOfSystemsFields] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[ReviewOfSystemsFieldsId] = @ReviewOfSystemsFieldsId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Review Of Systems Fields updated successfully.' [Message]
            , 200 [StatusCode]
            , @ReviewOfSystemsFieldsId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [prog].[ReviewOfSystemsFields] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[ReviewOfSystemsFieldsId] = @ReviewOfSystemsFieldsId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Review Of Systems Fields deleted successfully.' [Message]
            , 200 [StatusCode]
            , @ReviewOfSystemsFieldsId [Data];
    END
END