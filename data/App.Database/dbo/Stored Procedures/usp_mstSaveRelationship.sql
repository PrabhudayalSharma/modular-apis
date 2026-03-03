CREATE PROCEDURE [dbo].[usp_mstSaveRelationship] (
    @RelationshipID int = 0
    , @RelationshipName varchar(MAX) = ''
    , @RelationshipType int = 0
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
    SELECT @RelationshipID = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@RelationshipID, 0)
            END;

    -- In Update/Delete mode checking existance of records
    IF @Action IN (
            'U'
            , 'D'
            )
        AND NOT EXISTS (
            SELECT TOP 1 1
            FROM [mst].[MasterRelationship] t
            WHERE t.[RelationshipID] = @RelationshipID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Relationship does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterRelationship] (
            [RelationshipName]
            , [RelationshipType]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @RelationshipName [RelationshipName]
            , @RelationshipType [RelationshipType]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @RelationshipID = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Relationship saved successfully.' [Message]
            , 200 [StatusCode]
            , @RelationshipID [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[RelationshipName] = @RelationshipName
            , t.[RelationshipType] = @RelationshipType
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterRelationship] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[RelationshipID] = @RelationshipID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Relationship updated successfully.' [Message]
            , 200 [StatusCode]
            , @RelationshipID [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterRelationship] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[RelationshipID] = @RelationshipID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Relationship deleted successfully.' [Message]
            , 200 [StatusCode]
            , @RelationshipID [Data];
    END
END