CREATE PROCEDURE [dbo].[usp_progSaveExaminationType] (
    @ExaminationTypeId int = 0
    , @MentalStatusExaminationId int = 0
    , @MentalTypeName varchar(MAX) = ''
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
    SELECT @ExaminationTypeId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@ExaminationTypeId, 0)
            END;

    -- In Update/Delete mode checking existance of records
    IF @Action IN (
            'U'
            , 'D'
            )
        AND NOT EXISTS (
            SELECT TOP 1 1
            FROM [prog].[ExaminationType] t
            WHERE t.[ExaminationTypeId] = @ExaminationTypeId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Examination Type does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [prog].[ExaminationType] (
            [MentalStatusExaminationId]
            , [MentalTypeName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @MentalStatusExaminationId [MentalStatusExaminationId]
            , @MentalTypeName [MentalTypeName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @ExaminationTypeId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Examination Type saved successfully.' [Message]
            , 200 [StatusCode]
            , @ExaminationTypeId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[MentalStatusExaminationId] = @MentalStatusExaminationId
            , t.[MentalTypeName] = @MentalTypeName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [prog].[ExaminationType] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[ExaminationTypeId] = @ExaminationTypeId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Examination Type updated successfully.' [Message]
            , 200 [StatusCode]
            , @ExaminationTypeId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [prog].[ExaminationType] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[ExaminationTypeId] = @ExaminationTypeId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Examination Type deleted successfully.' [Message]
            , 200 [StatusCode]
            , @ExaminationTypeId [Data];
    END
END