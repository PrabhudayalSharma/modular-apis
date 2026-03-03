/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveDocumentType] (
    @DocumentTypeID INT = 0
    , @DocumentName NVARCHAR(MAX) = ''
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
    SELECT @DocumentTypeID = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@DocumentTypeID, 0)
            END;

    SELECT @DocumentName = LTRIM(RTRIM(ISNULL(@DocumentName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @DocumentName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Document Type should not be empty.' [Message]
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
            FROM [mst].[MasterDocumentType] t
            WHERE t.[DocumentName] = @DocumentName
                AND t.[DocumentTypeID] <> @DocumentTypeID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Document Type already exists.' [Message]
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
            FROM [mst].[MasterDocumentType] t
            WHERE t.[DocumentTypeID] = @DocumentTypeID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Document Type does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterDocumentType] (
            [DocumentName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @DocumentName [DocumentName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @DocumentTypeID = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Document Type saved successfully.' [Message]
            , 200 [StatusCode]
            , @DocumentTypeID [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[DocumentName] = @DocumentName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterDocumentType] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[DocumentTypeID] = @DocumentTypeID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Document Type updated successfully.' [Message]
            , 200 [StatusCode]
            , @DocumentTypeID [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterDocumentType] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[DocumentTypeID] = @DocumentTypeID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Document Type deleted successfully.' [Message]
            , 200 [StatusCode]
            , @DocumentTypeID [Data];
    END
END