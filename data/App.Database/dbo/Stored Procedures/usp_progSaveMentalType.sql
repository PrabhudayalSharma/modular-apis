CREATE PROCEDURE [dbo].[usp_progSaveMentalType] (
    @MentalTypeId int = 0
    , @ExaminationTypeId int = 0
    , @Name varchar(MAX) = ''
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
    SELECT @MentalTypeId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@MentalTypeId, 0)
            END;

    -- In Update/Delete mode checking existance of records
    IF @Action IN (
            'U'
            , 'D'
            )
        AND NOT EXISTS (
            SELECT TOP 1 1
            FROM [prog].[MentalType] t
            WHERE t.[MentalTypeId] = @MentalTypeId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Mental Type does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [prog].[MentalType] (
            [ExaminationTypeId]
            , [Name]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @ExaminationTypeId [ExaminationTypeId]
            , @Name [Name]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @MentalTypeId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Mental Type saved successfully.' [Message]
            , 200 [StatusCode]
            , @MentalTypeId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[ExaminationTypeId] = @ExaminationTypeId
            , t.[Name] = @Name
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [prog].[MentalType] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[MentalTypeId] = @MentalTypeId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Mental Type updated successfully.' [Message]
            , 200 [StatusCode]
            , @MentalTypeId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [prog].[MentalType] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[MentalTypeId] = @MentalTypeId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Mental Type deleted successfully.' [Message]
            , 200 [StatusCode]
            , @MentalTypeId [Data];
    END
END