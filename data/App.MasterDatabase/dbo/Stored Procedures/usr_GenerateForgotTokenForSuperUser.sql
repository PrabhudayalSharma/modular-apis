CREATE   PROCEDURE [dbo].[usr_GenerateForgotTokenForSuperUser]
	@email VARCHAR(500) = ''
AS
BEGIN
	DECLARE @id INT = 0;
	DECLARE @forgot_token NVARCHAR(50) = NEWID();

	SELECT	@id = u.[SuperAdminLoginId]
	FROM	[dbo].[SuperAdmin] u
	WHERE	u.[email] = @email
			AND u.[IsDeleted] = 0;

	IF ISNULL(@id, 0) = 0
		BEGIN
			SELECT	CAST(0 AS BIT) [IsSuccess]
					, 'User does not exists' [message];
			RETURN;
		END

	UPDATE	u
	SET		u.[ForgotToken] = @forgot_token
	FROM	[dbo].[SuperAdmin] u
	WHERE	u.[SuperAdminLoginId] = @id;

	SELECT	CAST(1 AS BIT) [IsSuccess]
			, @forgot_token [message];
END