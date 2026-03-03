CREATE PROCEDURE [dbo].[usp_admSaveRoles] (
    @RoleId int = 0
    , @RoleName nvarchar(MAX) = ''
    , @CodeKey nvarchar(MAX) = ''
    , @IsSystem bit = 0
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
    SELECT @RoleId = CASE 
            WHEN @Action = 'A'
                THEN 0
            ELSE ISNULL(@RoleId, 0)
            END;

    -- In Update/Delete mode checking existance of records
    IF @Action IN (
            'U'
            , 'D'
            )
        AND NOT EXISTS (
            SELECT TOP 1 1
            FROM [org].[Roles] t
            WHERE t.[RoleId] = @RoleId
                AND t.[IsActive] = 1
                AND t.[IsDeleted] = 0
            )
    BEGIN
        SELECT CAST(0 AS BIT) [IsSuccess]
            , 'Roles does not exists.' [Message]
            , 500 [StatusCode]
            , - 1 [Data]

        RETURN;
    END

	IF	@Action IN (
            'A'
            , 'U'
            )
			AND (
					ISNULL(@CodeKey, '') = ''
					OR EXISTS (	SELECT	TOP 1 1
								FROM	[org].[Roles] r
								WHERE	@CodeKey <> ''
										AND r.[CodeKey] = @CodeKey
										AND r.[RoleId] <> @RoleId
										AND r.[IsActive] = 1
										AND r.[IsDeleted] = 0
					)
			)
	BEGIN
			SELECT CAST(0 AS BIT) [IsSuccess]
				, 'Invalid code key or already exists.' [Message]
				, 500 [StatusCode]
				, - 1 [Data];
	END

    IF @Action = 'A'
    BEGIN
        INSERT INTO [org].[Roles] (
            [RoleName]
            , [CodeKey]
            , [IsSystem]
            , [CreatedBy]
            , [CreatedOn]
            , [CreatedIpAddress]
            , [IsActive]
            , [IsDeleted]
            )
        SELECT @RoleName [RoleName]
            , @CodeKey [CodeKey]
            , @IsSystem [IsSystem]
            , @UserId [CreatedBy]
            , GETUTCDATE() [CreatedOn]
            , @IpAddress [CreatedIpAddress]
            , 1 [IsActive]
            , 0 [IsDeleted];

        SELECT @RoleId = SCOPE_IDENTITY();

        SELECT CAST(1 AS BIT) [IsSuccess]
            , 'Roles saved successfully.' [Message]
            , 200 [StatusCode]
            , @RoleId [Data];
    END

    IF @Action = 'U'
	BEGIN
		UPDATE t
		SET t.[RoleName] = @RoleName
			, t.[CodeKey] = @CodeKey
			, t.[IsSystem] = @IsSystem
			, t.[LastModifiedBy] = @UserId
			, t.[LastModifiedOn] = GETUTCDATE()
			, t.[LastModifiedIpAddress] = @IpAddress
		FROM [org].[Roles] t
		WHERE t.[IsActive] = 1
			AND t.[IsDeleted] = 0
			AND t.[RoleId] = @RoleId;

		SELECT CAST(1 AS BIT) [IsSuccess]
			, 'Roles updated successfully.' [Message]
			, 200 [StatusCode]
			, @RoleId [Data];
	END

    IF @Action = 'D'
	BEGIN
		UPDATE t
		SET t.[IsActive] = 0
			, t.[IsDeleted] = 1
			, t.[DeletedBy] = @UserId
			, t.[DeletedOn] = GETUTCDATE()
			, t.[DeletedIpAddress] = @IpAddress
		FROM [org].[Roles] t
		WHERE t.[IsActive] = 1
			AND t.[IsDeleted] = 0
			AND t.[RoleId] = @RoleId;

		SELECT CAST(1 AS BIT) [IsSuccess]
			, 'Roles deleted successfully.' [Message]
			, 200 [StatusCode]
			, @RoleId [Data];
	END
END