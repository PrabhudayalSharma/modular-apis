/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSavePrescribeClinician] (
    @PrescribeClinicionID INT = 0
    , @PrescribeClinicionName NVARCHAR(MAX) = ''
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
    SELECT @PrescribeClinicionID = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@PrescribeClinicionID, 0)
            END;

    SELECT @PrescribeClinicionName = LTRIM(RTRIM(ISNULL(@PrescribeClinicionName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @PrescribeClinicionName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Prescribe Clinician should not be empty.' [Message]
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
            FROM [mst].[MasterPrescribeClinician] t
            WHERE t.[PrescribeClinicionName] = @PrescribeClinicionName
                AND t.[PrescribeClinicionID] <> @PrescribeClinicionID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Prescribe Clinician already exists.' [Message]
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
            FROM [mst].[MasterPrescribeClinician] t
            WHERE t.[PrescribeClinicionID] = @PrescribeClinicionID
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Prescribe Clinician does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [mst].[MasterPrescribeClinician] (
            [PrescribeClinicionName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @PrescribeClinicionName [PrescribeClinicionName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @PrescribeClinicionID = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Prescribe Clinician saved successfully.' [Message]
            , 200 [StatusCode]
            , @PrescribeClinicionID [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[PrescribeClinicionName] = @PrescribeClinicionName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [mst].[MasterPrescribeClinician] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[PrescribeClinicionID] = @PrescribeClinicionID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Prescribe Clinician updated successfully.' [Message]
            , 200 [StatusCode]
            , @PrescribeClinicionID [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [mst].[MasterPrescribeClinician] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[PrescribeClinicionID] = @PrescribeClinicionID;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Prescribe Clinician deleted successfully.' [Message]
            , 200 [StatusCode]
            , @PrescribeClinicionID [Data];
    END
END