/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveClaimStatus] (
    @MasterClaimStatusId INT = 0
    , @StatusName NVARCHAR(MAX) = ''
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
    SELECT @MasterClaimStatusId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@MasterClaimStatusId, 0)
            END;

    SELECT @StatusName = LTRIM(RTRIM(ISNULL(@StatusName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @StatusName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Claim Status should not be empty.' [Message]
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
            FROM [mst].[MasterClaimStatus] t
            WHERE t.[StatusName] = @StatusName
                AND t.[MasterClaimStatusId] <> @MasterClaimStatusId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Claim Status already exists.' [Message]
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
            FROM [mst].[MasterClaimStatus] t
            WHERE t.[MasterClaimStatusId] = @MasterClaimStatusId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Claim Status does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterClaimStatus] (
            [StatusName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @StatusName [StatusName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @MasterClaimStatusId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Claim Status saved successfully.' [Message]
            , 200 [StatusCode]
            , @MasterClaimStatusId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[StatusName] = @StatusName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterClaimStatus] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[MasterClaimStatusId] = @MasterClaimStatusId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Claim Status updated successfully.' [Message]
            , 200 [StatusCode]
            , @MasterClaimStatusId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterClaimStatus] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[MasterClaimStatusId] = @MasterClaimStatusId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Claim Status deleted successfully.' [Message]
            , 200 [StatusCode]
            , @MasterClaimStatusId [Data];
    END
END