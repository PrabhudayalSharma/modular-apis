/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveReferalSource] (
    @ReferalSourceID INT = 0
    , @ReferalSourceName NVARCHAR(MAX) = ''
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
    SELECT @ReferalSourceID = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@ReferalSourceID, 0)
            END;

    SELECT @ReferalSourceName = LTRIM(RTRIM(ISNULL(@ReferalSourceName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @ReferalSourceName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Referal Source should not be empty.' [Message]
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
            FROM [mst].[MasterReferalSource] t
            WHERE t.[ReferalSourceName] = @ReferalSourceName
                AND t.[ReferalSourceID] <> @ReferalSourceID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Referal Source already exists.' [Message]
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
            FROM [mst].[MasterReferalSource] t
            WHERE t.[ReferalSourceID] = @ReferalSourceID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Referal Source does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterReferalSource] (
            [ReferalSourceName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @ReferalSourceName [ReferalSourceName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @ReferalSourceID = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Referal Source saved successfully.' [Message]
            , 200 [StatusCode]
            , @ReferalSourceID [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[ReferalSourceName] = @ReferalSourceName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterReferalSource] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[ReferalSourceID] = @ReferalSourceID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Referal Source updated successfully.' [Message]
            , 200 [StatusCode]
            , @ReferalSourceID [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterReferalSource] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[ReferalSourceID] = @ReferalSourceID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Referal Source deleted successfully.' [Message]
            , 200 [StatusCode]
            , @ReferalSourceID [Data];
    END
END