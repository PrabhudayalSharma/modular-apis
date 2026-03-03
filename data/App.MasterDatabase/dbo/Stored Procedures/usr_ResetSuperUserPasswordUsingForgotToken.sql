CREATE   PROCEDURE [dbo].[usr_ResetSuperUserPasswordUsingForgotToken]
	@id INT = 0,
	@forgot_token NVARCHAR(50) = '',
	@new_password NVARCHAR(50) = ''
AS
BEGIN
	DECLARE @db_forgot_token NVARCHAR(50) = '';

	SELECT	@db_forgot_token = u.[ForgotToken]
	FROM	[dbo].[SuperAdmin] u
	WHERE	u.[SuperAdminLoginId] = @id;

	IF	ISNULL(@forgot_token, '') = ''
		OR ISNULL(@db_forgot_token, '') = ''
		OR ISNULL(@forgot_token, '') <> ISNULL(@db_forgot_token, '')
		BEGIN
			SELECT	CAST(0 AS BIT) [IsSuccess]
					, 'Token mismatch.' [Message];
			RETURN;
		END

	UPDATE	u
	SET		u.[ForgotToken] = NULL
			, u.[Password] = [dbo].[udf_EncryptText](u.[Guid], @new_password)
			, u.[LastModifiedBy] = @id
			, u.[LastModifiedOn] = GETUTCDATE()
	FROM	[dbo].[SuperAdmin] u
	WHERE	u.[SuperAdminLoginId] = @id;

	SELECT	CAST(1 AS BIT) [IsSuccess]
			, 'Password reset successfully. Try login with new password.' [message];
END