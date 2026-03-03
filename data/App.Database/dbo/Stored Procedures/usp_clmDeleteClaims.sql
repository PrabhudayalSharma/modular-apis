CREATE PROCEDURE [dbo].[usp_clmDeleteClaims]
(
	@ClaimIds NVARCHAR(MAX) = ''
	, @UserId INT = 0
	, @IpAddress NVARCHAR(MAX) = ''
)
AS
BEGIN
	SET NOCOUNT ON;
	SELECT @claimIds = ISNULL(@claimIds, '');

	UPDATE	t
	SET		t.[IsActive] = 0
			, t.[IsDeleted] = 1
			, t.[DeletedBy] = @UserId
			, t.[DeletedOn] = GETUTCDATE()
			, t.[DeletedIpAddress] = @IpAddress
	FROM	[clm].[Claims] t
			JOIN STRING_SPLIT(ISNULL(@ClaimIds, ''), ',') x
				ON t.[ClaimId] = x.[value]
END