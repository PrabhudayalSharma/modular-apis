CREATE   PROCEDURE [dbo].[usp_mstUpdateMasterPreference]
(
	@SiteKey VARCHAR(MAX),
	@Key VARCHAR(MAX),
	@Value VARCHAR(MAX),
	@UserId INT,
	@organizationId INT = 0
)
AS
BEGIN
	SET	@organizationId = ISNULL(@organizationId, 0);
	
	IF EXISTS (	SELECT	TOP 1 1
				FROM	[dbo].[SitePreference] t
				WHERE	t.[SiteKey] = @SiteKey
						AND t.[Key] = @Key
						--AND t.[OrganizationId] = @organizationId
	)
	BEGIN
		UPDATE	t
		SET		t.[Value] = CASE WHEN t.[SiteKey]
								NOT IN('application_logo'
									, 'application_favicon'
									, 'email_template')
								THEN [dbo].[udf_EncryptText](t.[SiteKey], @Value)
								ELSE @Value
							END
				, t.[LastModifiedBy] = @UserId
				, t.[LastModifiedOn] = GETUTCDATE()
		FROM	[dbo].[SitePreference] t
		WHERE	t.[SiteKey] = @SiteKey
				AND t.[Key] = @Key
				--AND t.[OrganizationId] = @organizationId;
		RETURN 1;
	END

	INSERT [dbo].[SitePreference]
	(
		[SiteKey]
		, [Key]
		, [Value]
		, [IsActive]
		, [IsDeleted]
		, [CreatedBy]
		, [CreatedOn]
		--, [OrganizationId]
	)
	SELECT	@SiteKey [SiteKey]
			, @Key [Key]
			, CASE WHEN @SiteKey
					NOT IN('application_logo'
						, 'application_favicon'
						, 'email_template')
					THEN [dbo].[udf_EncryptText](@SiteKey, @Value)
					ELSE @Value
				END [Value]
			, 1 [IsActive]
			, 0 [IsDeleted]
			, @UserId [CreatedBy]
			, GETUTCDATE() [CreatedOn]
			--, @organizationId [OrganizationId]

	RETURN 1;
END