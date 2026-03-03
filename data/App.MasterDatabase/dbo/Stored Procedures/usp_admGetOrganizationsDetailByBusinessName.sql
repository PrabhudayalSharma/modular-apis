CREATE PROCEDURE [dbo].[usp_admGetOrganizationsDetailByBusinessName]
	@BusinessName NVARCHAR(500) = ''
AS
BEGIN
	SET NOCOUNT ON;

	SELECT	org.*
	FROM	[dbo].[OrganizationsDetail] org
	WHERE	org.[Businessname] = @BusinessName
			AND org.[IsDeleted] = 0;
END