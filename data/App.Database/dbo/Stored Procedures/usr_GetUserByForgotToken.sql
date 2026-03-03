CREATE PROCEDURE [dbo].[usr_GetUserByForgotToken]
	@forgot_token NVARCHAR(50) = ''
AS
BEGIN
	SELECT	u.[UserId] [id]
			, u.[FirstName] [first_name]
			, u.[LastName] [last_name]
			, ISNULL([dbo].[udf_DecryptText](u.[guid], u.[email]), u.[email]) [email]
			, '' [password_hash]
			, u.[MobileNo] [mobile_no]
			, u.[UserTimeZone] [user_timezone]
			, r.[RoleName] [role_name]
			, u.[OrganizationId]
			, 'NA' [OrganizationName]
	FROM	[org].[User] u
			JOIN [org].[Roles] r
				ON u.[RoleId] = r.[RoleId]
					AND r.[IsActive] = 1
	WHERE	u.[IsActive] = 1
			AND u.[ForgotToken] = @forgot_token;
END