/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveSpecialitys] (
    @SpecialityID INT = 0
    , @SpecialityName NVARCHAR(MAX) = ''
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
    SELECT @SpecialityID = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@SpecialityID, 0)
            END;

    SELECT @SpecialityName = LTRIM(RTRIM(ISNULL(@SpecialityName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @SpecialityName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Specialitys should not be empty.' [Message]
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
            FROM [mst].[MasterSpecialitys] t
            WHERE t.[SpecialityName] = @SpecialityName
                AND t.[SpecialityID] <> @SpecialityID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Specialitys already exists.' [Message]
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
            FROM [mst].[MasterSpecialitys] t
            WHERE t.[SpecialityID] = @SpecialityID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Specialitys does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterSpecialitys] (
            [SpecialityName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @SpecialityName [SpecialityName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @SpecialityID = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Specialitys saved successfully.' [Message]
            , 200 [StatusCode]
            , @SpecialityID [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[SpecialityName] = @SpecialityName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterSpecialitys] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[SpecialityID] = @SpecialityID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Specialitys updated successfully.' [Message]
            , 200 [StatusCode]
            , @SpecialityID [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterSpecialitys] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[SpecialityID] = @SpecialityID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Specialitys deleted successfully.' [Message]
            , 200 [StatusCode]
            , @SpecialityID [Data];
    END
END