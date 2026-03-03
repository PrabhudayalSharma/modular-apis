/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSavePsychotherapy] (
    @MasterPsychotherapyId INT = 0
    , @Name NVARCHAR(MAX) = ''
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
    SELECT @MasterPsychotherapyId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@MasterPsychotherapyId, 0)
            END;

    SELECT @Name = LTRIM(RTRIM(ISNULL(@Name, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @Name = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Psychotherapy should not be empty.' [Message]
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
            FROM [prog].[MasterPsychotherapy] t
            WHERE t.[Name] = @Name
                AND t.[MasterPsychotherapyId] <> @MasterPsychotherapyId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Psychotherapy already exists.' [Message]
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
            FROM [prog].[MasterPsychotherapy] t
            WHERE t.[MasterPsychotherapyId] = @MasterPsychotherapyId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Psychotherapy does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [prog].[MasterPsychotherapy] (
            [Name]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @Name [Name]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @MasterPsychotherapyId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Psychotherapy saved successfully.' [Message]
            , 200 [StatusCode]
            , @MasterPsychotherapyId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[Name] = @Name
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [prog].[MasterPsychotherapy] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[MasterPsychotherapyId] = @MasterPsychotherapyId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Psychotherapy updated successfully.' [Message]
            , 200 [StatusCode]
            , @MasterPsychotherapyId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [prog].[MasterPsychotherapy] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[MasterPsychotherapyId] = @MasterPsychotherapyId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Psychotherapy deleted successfully.' [Message]
            , 200 [StatusCode]
            , @MasterPsychotherapyId [Data];
    END
END