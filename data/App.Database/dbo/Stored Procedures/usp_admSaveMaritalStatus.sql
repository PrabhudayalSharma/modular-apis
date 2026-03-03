/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveMaritalStatus] (
    @MaritalStatusId INT = 0
    , @MaritalStatusName NVARCHAR(MAX) = ''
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
    SELECT @MaritalStatusId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@MaritalStatusId, 0)
            END;

    SELECT @MaritalStatusName = LTRIM(RTRIM(ISNULL(@MaritalStatusName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @MaritalStatusName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Marital Status should not be empty.' [Message]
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
            FROM [mst].[MasterMaritalStatus] t
            WHERE t.[MaritalStatusName] = @MaritalStatusName
                AND t.[MaritalStatusId] <> @MaritalStatusId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Marital Status already exists.' [Message]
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
            FROM [mst].[MasterMaritalStatus] t
            WHERE t.[MaritalStatusId] = @MaritalStatusId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Marital Status does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterMaritalStatus] (
            [MaritalStatusName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @MaritalStatusName [MaritalStatusName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @MaritalStatusId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Marital Status saved successfully.' [Message]
            , 200 [StatusCode]
            , @MaritalStatusId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[MaritalStatusName] = @MaritalStatusName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterMaritalStatus] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[MaritalStatusId] = @MaritalStatusId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Marital Status updated successfully.' [Message]
            , 200 [StatusCode]
            , @MaritalStatusId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterMaritalStatus] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[MaritalStatusId] = @MaritalStatusId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Marital Status deleted successfully.' [Message]
            , 200 [StatusCode]
            , @MaritalStatusId [Data];
    END
END