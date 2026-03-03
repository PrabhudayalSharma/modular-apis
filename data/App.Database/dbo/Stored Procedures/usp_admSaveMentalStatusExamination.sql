/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveMentalStatusExamination] (
    @MentalStatusExaminationId INT = 0
    , @TypeName NVARCHAR(MAX) = ''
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
    SELECT @MentalStatusExaminationId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@MentalStatusExaminationId, 0)
            END;

    SELECT @TypeName = LTRIM(RTRIM(ISNULL(@TypeName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @TypeName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Mental Status Examination should not be empty.' [Message]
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
            FROM [prog].[MentalStatusExamination] t
            WHERE t.[TypeName] = @TypeName
                AND t.[MentalStatusExaminationId] <> @MentalStatusExaminationId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Mental Status Examination already exists.' [Message]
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
            FROM [prog].[MentalStatusExamination] t
            WHERE t.[MentalStatusExaminationId] = @MentalStatusExaminationId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Mental Status Examination does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [prog].[MentalStatusExamination] (
            [TypeName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @TypeName [TypeName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @MentalStatusExaminationId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Mental Status Examination saved successfully.' [Message]
            , 200 [StatusCode]
            , @MentalStatusExaminationId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[TypeName] = @TypeName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [prog].[MentalStatusExamination] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[MentalStatusExaminationId] = @MentalStatusExaminationId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Mental Status Examination updated successfully.' [Message]
            , 200 [StatusCode]
            , @MentalStatusExaminationId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [prog].[MentalStatusExamination] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[MentalStatusExaminationId] = @MentalStatusExaminationId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Mental Status Examination deleted successfully.' [Message]
            , 200 [StatusCode]
            , @MentalStatusExaminationId [Data];
    END
END