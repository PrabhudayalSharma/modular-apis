CREATE PROCEDURE [dbo].[usp_mstSaveICDCode] (
    @ICDCodeId int = 0
    , @ICDCode varchar(MAX) = ''
    , @ICDCodeDesc varchar(MAX) = ''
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
    SELECT @ICDCodeId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@ICDCodeId, 0)
            END;

    -- In Update/Delete mode checking existance of records
    IF @Action IN (
            'U'
            , 'D'
            )
        AND NOT EXISTS (
            SELECT TOP 1 1
            FROM [mst].[MasterICDCode] t
            WHERE t.[ICDCodeId] = @ICDCodeId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'ICDCode does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterICDCode] (
            [ICDCode]
            , [ICDCodeDesc]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @ICDCode [ICDCode]
            , @ICDCodeDesc [ICDCodeDesc]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @ICDCodeId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'ICDCode saved successfully.' [Message]
            , 200 [StatusCode]
            , @ICDCodeId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[ICDCode] = @ICDCode
            , t.[ICDCodeDesc] = @ICDCodeDesc
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterICDCode] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[ICDCodeId] = @ICDCodeId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'ICDCode updated successfully.' [Message]
            , 200 [StatusCode]
            , @ICDCodeId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterICDCode] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[ICDCodeId] = @ICDCodeId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'ICDCode deleted successfully.' [Message]
            , 200 [StatusCode]
            , @ICDCodeId [Data];
    END
END