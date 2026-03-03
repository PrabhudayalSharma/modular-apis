/*--------------------------------------------*/
CREATE PROCEDURE [dbo].[usp_admSaveLateCancellationPlan] (
    @PlanId INT = 0
    , @PlanName NVARCHAR(MAX) = ''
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
    SELECT @PlanId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@PlanId, 0)
            END;

    SELECT @PlanName = LTRIM(RTRIM(ISNULL(@PlanName, '')));

    -- In Add/Update mode validating inputs
    IF @Action IN (
            'A'
            , 'U'
            )
        AND @PlanName = ''
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Late Cancellation Plan should not be empty.' [Message]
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
            FROM [prog].[MasterLateCancellationPlan] t
            WHERE t.[PlanName] = @PlanName
                AND t.[PlanId] <> @PlanId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Late Cancellation Plan already exists.' [Message]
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
            FROM [prog].[MasterLateCancellationPlan] t
            WHERE t.[PlanId] = @PlanId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Late Cancellation Plan does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [prog].[MasterLateCancellationPlan] (
            [PlanName]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @PlanName [PlanName]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @PlanId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Late Cancellation Plan saved successfully.' [Message]
            , 200 [StatusCode]
            , @PlanId [Data];
    END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[PlanName] = @PlanName
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [prog].[MasterLateCancellationPlan] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[PlanId] = @PlanId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Late Cancellation Plan updated successfully.' [Message]
            , 200 [StatusCode]
            , @PlanId [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [prog].[MasterLateCancellationPlan] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[PlanId] = @PlanId;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Late Cancellation Plan deleted successfully.' [Message]
            , 200 [StatusCode]
            , @PlanId [Data];
    END
END