/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveEthinicity] (
    @EthinicityId INT = 0
    , @EthinicityName NVARCHAR(MAX) = ''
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
    SELECT @EthinicityId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@EthinicityId, 0)
            END;

    SELECT @EthinicityName = LTRIM(RTRIM(ISNULL(@EthinicityName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @EthinicityName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Ethinicity should not be empty.' [Message]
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
            FROM [mst].[MasterEthinicity] t
            WHERE t.[EthinicityName] = @EthinicityName
                AND t.[EthinicityId] <> @EthinicityId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Ethinicity already exists.' [Message]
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
            FROM [mst].[MasterEthinicity] t
            WHERE t.[EthinicityId] = @EthinicityId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Ethinicity does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterEthinicity] (
            [EthinicityName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @EthinicityName [EthinicityName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @EthinicityId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Ethinicity saved successfully.' [Message]
            , 200 [StatusCode]
            , @EthinicityId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[EthinicityName] = @EthinicityName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterEthinicity] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[EthinicityId] = @EthinicityId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Ethinicity updated successfully.' [Message]
            , 200 [StatusCode]
            , @EthinicityId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterEthinicity] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[EthinicityId] = @EthinicityId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Ethinicity deleted successfully.' [Message]
            , 200 [StatusCode]
            , @EthinicityId [Data];
    END
END