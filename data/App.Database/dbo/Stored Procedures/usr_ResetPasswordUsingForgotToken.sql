CREATE   PROCEDURE [dbo].[usr_ResetPasswordUsingForgotToken]
	@id INT = 0,
	@forgot_token NVARCHAR(50) = '',
	@new_password NVARCHAR(50) = ''
AS
BEGIN
	DECLARE @db_forgot_token NVARCHAR(50) = '';

	SELECT	@db_forgot_token = u.[ForgotToken]
	FROM	[org].[User] u
	WHERE	u.[IsActive] = 1
			AND u.[IsDeleted] = 0
			AND u.[UserId] = @id;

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
			, u.[password] = [dbo].[udf_EncryptText](u.[Guid], @new_password)
			, u.[LastModifiedBy] = @id
			, u.[LastModifiedOn] = GETUTCDATE()
	FROM	[org].[User] u
	WHERE	u.[IsActive] = 1
			AND u.[IsDeleted] = 0
			AND u.[UserId] = @id;

	SELECT	CAST(1 AS BIT) [IsSuccess]
			, 'Password reset successfully. Try login with new password.' [Message];
END