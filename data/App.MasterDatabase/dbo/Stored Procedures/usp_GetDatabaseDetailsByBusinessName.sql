CREATE PROCEDURE [dbo].[usp_GetDatabaseDetailsByBusinessName]
	@BusinessName NVARCHAR(500) = ''
AS
BEGIN
	SET NOCOUNT ON;

	SELECT	t.[DatabaseDetailId]
			, t.[ServerName]
			, t.[DatabaseName]
			, ISNULL([dbo].[udf_DecryptText](t.[Guid], t.[UserName]), t.[UserName]) [UserName]
			, ISNULL([dbo].[udf_DecryptText](t.[Guid], t.[Password]), t.[Password]) [Password]
			, t.[ConnectionString]
			, t.[IsCentralised]
			, t.[IsActive]
			, t.[IsDeleted]
	FROM	[dbo].[OrganizationDatabaseDetail] t
			JOIN [dbo].[OrganizationsDetail] org
				ON t.[DatabaseDetailId] = org.[DatabaseDetailId]
	WHERE	org.[Businessname] = @BusinessName
			AND t.[IsDeleted] = 0
			AND org.[IsDeleted] = 0;
END