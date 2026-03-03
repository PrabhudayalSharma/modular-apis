CREATE PROCEDURE [dbo].[usr_GetSuperUserDetails]
	@email VARCHAR(500) = ''
	, @is_password BIT = 0
AS
BEGIN
	SELECT	u.[SuperAdminLoginId] [id]
			, u.[FirstName] [first_name]
			, u.[LastName] [last_name]
			, u.[email]
			, CASE WHEN @is_password = 1
				THEN [dbo].[udf_DecryptText](u.[Guid], u.[password])
				ELSE '' END [password_hash]
			, u.[PhoneNumber] [mobile_no]
			, 'PST' [user_timezone]
			, 'SuperAdmin' [role_name]
			, 0 [OrganizationId]
			, 'NA' [OrganizationName]
			, 0 [RoleId]
			, 0 [TransId]
	FROM	[dbo].[SuperAdmin] u
	WHERE	u.[email] = @email
			AND u.[IsDeleted] = 0;
END