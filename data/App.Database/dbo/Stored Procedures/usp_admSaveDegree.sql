/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveDegree] (
    @MasterDegreeId INT = 0
    , @DegreeName NVARCHAR(MAX) = ''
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
    SELECT @MasterDegreeId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@MasterDegreeId, 0)
            END;

    SELECT @DegreeName = LTRIM(RTRIM(ISNULL(@DegreeName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @DegreeName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Degree should not be empty.' [Message]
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
            FROM [mst].[MasterDegree] t
            WHERE t.[DegreeName] = @DegreeName
                AND t.[MasterDegreeId] <> @MasterDegreeId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Degree already exists.' [Message]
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
            FROM [mst].[MasterDegree] t
            WHERE t.[MasterDegreeId] = @MasterDegreeId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Degree does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterDegree] (
            [DegreeName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @DegreeName [DegreeName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @MasterDegreeId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Degree saved successfully.' [Message]
            , 200 [StatusCode]
            , @MasterDegreeId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[DegreeName] = @DegreeName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterDegree] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[MasterDegreeId] = @MasterDegreeId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Degree updated successfully.' [Message]
            , 200 [StatusCode]
            , @MasterDegreeId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterDegree] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[MasterDegreeId] = @MasterDegreeId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Degree deleted successfully.' [Message]
            , 200 [StatusCode]
            , @MasterDegreeId [Data];
    END
END