CREATE PROCEDURE [dbo].[usp_admSaveSuperAdminLoginInfo] (
    @Id int = 0
    , @LoginUserId nvarchar(MAX) = ''
    , @LoginUserName nvarchar(MAX) = ''
    , @LoginUserIP nvarchar(MAX) = ''
    , @LoginTime datetime2 = null
    , @LoginStatus nvarchar(MAX) = ''
    , @LoginAccessFailedCount int = 0
    , @IsUserLocked bit = 0
    , @DeviceId nvarchar(MAX) = ''
    , @LogoutTime datetime2 = null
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
    SELECT @Id = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@Id, 0)
            END;

    -- In Update/Delete mode checking existance of records
    IF @Action IN (
            'U'
            , 'D'
            )
        AND NOT EXISTS (
            SELECT TOP 1 1
            FROM [dbo].[LoginInfo] t
            WHERE t.[Id] = @Id
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Login Info does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [dbo].[LoginInfo] (
            [LoginUserId]
            , [LoginUserName]
            , [LoginUserIP]
            , [LoginTime]
            , [LoginStatus]
            , [LoginAccessFailedCount]
            , [IsUserLocked]
            , [DeviceId]
            , [LogoutTime]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @LoginUserId [LoginUserId]
            , @LoginUserName [LoginUserName]
            , @LoginUserIP [LoginUserIP]
            , @LoginTime [LoginTime]
            , @LoginStatus [LoginStatus]
            , @LoginAccessFailedCount [LoginAccessFailedCount]
            , @IsUserLocked [IsUserLocked]
            , @DeviceId [DeviceId]
            , @LogoutTime [LogoutTime]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @Id = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Login Info saved successfully.' [Message]
            , 200 [StatusCode]
            , @Id [Data];
    
		IF @LoginStatus = 'LoginSuccess'
			BEGIN
				UPDATE	u
				SET		u.[IsLoggedin] = 1
						, u.[LastLoggedinTime] = GETUTCDATE()
				FROM	[dbo].[SuperAdmin] u
				WHERE	u.[SuperAdminLoginId] = @LoginUserId;
			END
	
		IF @LoginStatus = 'LogoutSuccess'
			BEGIN
				UPDATE	u
				SET		u.[IsLoggedin] = 0
						, u.[LastLoggedoutTime] = GETUTCDATE()
				FROM	[dbo].[SuperAdmin] u
				WHERE	u.[SuperAdminLoginId] = @LoginUserId;
			END
	END

    IF @Action = 'U'
    BEGIN
        UPDATE t
        SET t.[LoginUserId] = @LoginUserId
            , t.[LoginUserName] = @LoginUserName
            , t.[LoginUserIP] = @LoginUserIP
            , t.[LoginTime] = @LoginTime
            , t.[LoginStatus] = @LoginStatus
            , t.[LoginAccessFailedCount] = @LoginAccessFailedCount
            , t.[IsUserLocked] = @IsUserLocked
            , t.[DeviceId] = @DeviceId
            , t.[LogoutTime] = @LogoutTime
            , t.[LastModifiedBy] = @UserId
            , t.[LastModifiedOn] = GETUTCDATE()
            , t.[LastModifiedIpAddress] = @IpAddress
        FROM [dbo].[LoginInfo] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[Id] = @Id;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Login Info updated successfully.' [Message]
            , 200 [StatusCode]
            , @Id [Data];
    END

    IF @Action = 'D'
    BEGIN
        UPDATE t
        SET t.[IsActive] = 0
            , t.[IsDeleted] = 1
            , t.[DeletedBy] = @UserId
            , t.[DeletedOn] = GETUTCDATE()
            , t.[DeletedIpAddress] = @IpAddress
        FROM [dbo].[LoginInfo] t
        WHERE t.[IsActive] = 1
            AND t.[IsDeleted] = 0
            AND t.[Id] = @Id;

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Login Info deleted successfully.' [Message]
            , 200 [StatusCode]
            , @Id [Data];
    END
END