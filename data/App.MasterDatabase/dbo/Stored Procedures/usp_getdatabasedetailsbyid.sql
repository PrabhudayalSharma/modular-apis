CREATE   PROCEDURE [dbo].[usp_getdatabasedetailsbyid]
	@OrganizationsDetailId INT = 0
AS
BEGIN
	SET NOCOUNT ON;

	SELECT	t.*
	FROM	[dbo].[OrganizationDatabaseDetail] t
			JOIN [dbo].[OrganizationsDetail] org
				ON t.[DatabaseDetailId] = org.[DatabaseDetailId]
	WHERE	org.[OrganizationsDetailId] = @OrganizationsDetailId
			AND t.[IsDeleted] = 0
			AND org.[IsDeleted] = 0;
END