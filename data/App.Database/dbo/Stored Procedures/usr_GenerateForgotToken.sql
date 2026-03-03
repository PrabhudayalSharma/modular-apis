CREATE PROCEDURE [dbo].[usr_GenerateForgotToken]
	@email VARCHAR(500) = ''
AS
BEGIN
	DECLARE @id INT = 0;
	DECLARE @forgot_token NVARCHAR(50) = NEWID();

	SELECT	@id = u.[UserId]
	FROM	[org].[User] u
	WHERE	u.[IsActive] = 1
			AND u.[IsDeleted] = 0
			AND ISNULL([dbo].[udf_DecryptText](u.[guid], u.[email]), u.[email]) = @email;

	IF ISNULL(@id, 0) = 0
		BEGIN
			SELECT	CAST(0 AS BIT) [IsSuccess]
					, 'User does not exists' [Message];
			RETURN;
		END

	UPDATE	u
	SET		u.[ForgotToken] = @forgot_token
	FROM	[org].[User] u
	WHERE	u.[UserId] = @id;

	SELECT	CAST(1 AS BIT) [IsSuccess]
			, @forgot_token [Message];
END