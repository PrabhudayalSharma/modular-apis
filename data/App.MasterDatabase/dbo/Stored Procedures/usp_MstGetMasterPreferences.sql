CREATE PROCEDURE [dbo].[usp_MstGetMasterPreferences]
	@keys VARCHAR(MAX) = '',
	@organizationId INT = 0
AS
BEGIN
	DECLARE @tbl_SitePreference TABLE
	(
		[PreferenceId] INT
		, [SiteKey] NVARCHAR(MAX)
		, [Key] NVARCHAR(MAX)
		, [Value] NVARCHAR(MAX)
		, [IsFound] BIT
	);

	INSERT INTO @tbl_SitePreference
	(
		[SiteKey]
		, [Key]
		, [IsFound]
	)
	SELECT 'application_favicon' [SiteKey], 'Key' [Key], 0 [IsFound]
	UNION SELECT 'application_logo' [SiteKey], 'Key' [Key], 0 [IsFound]
	UNION SELECT 'application_primary_color' [SiteKey], 'Key' [Key], 0 [IsFound]
	UNION SELECT 'application_title' [SiteKey], 'Key' [Key], 0 [IsFound]
	UNION SELECT 'aws_s3_options' [SiteKey], 'AccessKey' [Key], 0 [IsFound]
	UNION SELECT 'aws_s3_options' [SiteKey], 'BucketName' [Key], 0 [IsFound]
	UNION SELECT 'aws_s3_options' [SiteKey], 'RegionName' [Key], 0 [IsFound]
	UNION SELECT 'aws_s3_options' [SiteKey], 'SecretKey' [Key], 0 [IsFound]
	UNION SELECT 'email_template' [SiteKey], 'Key' [Key], 0 [IsFound]
	UNION SELECT 'open_tok_options' [SiteKey], 'APIKey' [Key], 0 [IsFound]
	UNION SELECT 'open_tok_options' [SiteKey], 'APISecret' [Key], 0 [IsFound]
	UNION SELECT 'open_tok_options' [SiteKey], 'APIUrl' [Key], 0 [IsFound]
	UNION SELECT 'sender_email' [SiteKey], 'Key' [Key], 0 [IsFound]
	UNION SELECT 'sengrid_api_key' [SiteKey], 'Key' [Key], 0 [IsFound]
	UNION SELECT 'claim_md_options' [SiteKey], 'AccountKey' [Key], 0 [IsFound]
	UNION SELECT 'claim_md_options' [SiteKey], 'UploadUrl' [Key], 0 [IsFound]
	UNION SELECT 'claim_md_options' [SiteKey], 'UploadUrl' [Key], 0 [IsFound]
	UNION SELECT 'stripe_options' [SiteKey], 'Key' [Key], 0 [IsFound]
	;
	
	UPDATE	t
	SET		t.[IsFound] = 1
	FROM	@tbl_SitePreference t
			JOIN STRING_SPLIT(ISNULL(@keys, ''), ',') x
				ON t.[SiteKey] = x.[value];
	
	DELETE	t
	FROM	@tbl_SitePreference t
	WHERE	t.IsFound = 0;

	UPDATE	t
	SET		t.[PreferenceId] = x.[PreferenceId]
			, t.[Value] = x.[Value]
	FROM	@tbl_SitePreference t
			JOIN [dbo].[SitePreference] x
				ON t.[SiteKey] = x.[SiteKey]
				AND t.[Key] = x.[Key]
	WHERE	x.[IsActive] = 1
			AND x.[IsDeleted] = 0

	SELECT	ISNULL(t.[PreferenceId], 0) [PreferenceId]
			, t.[SiteKey]
			, t.[Key]
			, ISNULL((CASE WHEN t.[SiteKey]
							NOT IN('application_logo'
								, 'application_favicon'
								, 'email_template')
							THEN [dbo].[udf_DecryptText](t.[SiteKey], t.[Value])
							ELSE t.[Value]
						END), '') [Value]
	FROM	@tbl_SitePreference t;
END