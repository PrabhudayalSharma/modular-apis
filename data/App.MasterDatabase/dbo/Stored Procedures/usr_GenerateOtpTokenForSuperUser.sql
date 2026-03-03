CREATE   PROCEDURE [dbo].[usr_GenerateOtpTokenForSuperUser]
	@email VARCHAR(500) = ''
AS
BEGIN
	DECLARE @id INT = 0;
	DECLARE @otp_token NVARCHAR(10) 
		= REPLACE(LEFT(CAST(CEILING((100000 + RAND() * 999999)) AS NVARCHAR(30)), 6), '.', '0');

	SELECT	@id = u.[SuperAdminLoginId]
	FROM	[dbo].[SuperAdmin] u
	WHERE	u.[email] = @email
			AND u.[IsDeleted] = 0;

	IF ISNULL(@id, 0) = 0
		BEGIN
			SELECT	CAST(0 AS BIT) [IsSuccess]
					, 'User does not exists' [Message];
			RETURN;
		END

	UPDATE	u
	SET		u.[OtpToken] = @otp_token
			, u.[OtpExpiry] = DATEADD(MINUTE, 15, GETUTCDATE())
	FROM	[dbo].[SuperAdmin] u
	WHERE	u.[SuperAdminLoginId] = @id;

	SELECT	CAST(1 AS BIT) [IsSuccess]
			, @otp_token [Message];
END