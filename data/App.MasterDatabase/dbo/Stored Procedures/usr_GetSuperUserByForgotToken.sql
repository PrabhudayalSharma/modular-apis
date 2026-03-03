CREATE   PROCEDURE [dbo].[usr_GetSuperUserByForgotToken]
	@forgot_token NVARCHAR(50) = ''
AS
BEGIN
	SELECT	u.[SuperAdminLoginId] [id]
			, u.[FirstName] [first_name]
			, u.[LastName] [last_name]
			, u.[email]
			, '' [password_hash]
			, u.[PhoneNumber] [mobile_no]
			, 'PST' [user_timezone]
			, 'SuperAdmin' [role_name]
			, 0 [OrganizationId]
			, 'NA' [OrganizationName]
	FROM	[SuperAdmin] u
	WHERE	u.[ForgotToken] = @forgot_token
			AND u.[IsDeleted] = 0;
END