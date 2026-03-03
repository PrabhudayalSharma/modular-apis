/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSavePayRollgroups] (
    @PayRollGroupID INT = 0
    , @PayRollGroupName NVARCHAR(MAX) = ''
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
    SELECT @PayRollGroupID = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@PayRollGroupID, 0)
            END;

    SELECT @PayRollGroupName = LTRIM(RTRIM(ISNULL(@PayRollGroupName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @PayRollGroupName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Pay Rollgroups should not be empty.' [Message]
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
            FROM [mst].[MasterPayRollgroups] t
            WHERE t.[PayRollGroupName] = @PayRollGroupName
                AND t.[PayRollGroupID] <> @PayRollGroupID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Pay Rollgroups already exists.' [Message]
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
            FROM [mst].[MasterPayRollgroups] t
            WHERE t.[PayRollGroupID] = @PayRollGroupID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Pay Rollgroups does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterPayRollgroups] (
            [PayRollGroupName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @PayRollGroupName [PayRollGroupName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @PayRollGroupID = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Pay Rollgroups saved successfully.' [Message]
            , 200 [StatusCode]
            , @PayRollGroupID [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[PayRollGroupName] = @PayRollGroupName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterPayRollgroups] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[PayRollGroupID] = @PayRollGroupID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Pay Rollgroups updated successfully.' [Message]
            , 200 [StatusCode]
            , @PayRollGroupID [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterPayRollgroups] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[PayRollGroupID] = @PayRollGroupID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Pay Rollgroups deleted successfully.' [Message]
            , 200 [StatusCode]
            , @PayRollGroupID [Data];
    END
END