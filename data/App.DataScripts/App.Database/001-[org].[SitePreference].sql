INSERT INTO [org].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedBy]
	, [CreatedOn]
	, [OrganizationId]
)
SELECT	'application_logo' [SiteKey]
		, 'Key' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, 1 [CreatedBy]
		, GETUTCDATE() [CreatedOn]
		, 1 [OrganizationId]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[org].[SitePreference]
					WHERE	[SiteKey] = 'application_logo');
GO

INSERT INTO [org].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
	, [OrganizationId]
)
SELECT	'application_primary_color' [SiteKey]
		, 'Key' [Key]
		, '#0018A4' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
		, 1 [OrganizationId]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[org].[SitePreference]
					WHERE	[SiteKey] = 'application_primary_color');
GO

INSERT INTO [org].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
	, [OrganizationId]
)
SELECT	'application_title' [SiteKey]
		, 'Key' [Key]
		, 'Application Title' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
		, 1 [OrganizationId]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[org].[SitePreference]
					WHERE	[SiteKey] = 'application_title');
GO

INSERT INTO [org].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
	, [OrganizationId]
)
SELECT	'application_favicon' [SiteKey]
		, 'Key' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
		, 1 [OrganizationId]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[org].[SitePreference]
					WHERE	[SiteKey] = 'application_favicon');
GO

INSERT INTO [org].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
	, [OrganizationId]
)
SELECT	'sengrid_api_key' [SiteKey]
		, 'Key' [Key]
		, 'YOUR_API_KEY' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
		, 1 [OrganizationId]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[org].[SitePreference]
					WHERE	[SiteKey] = 'sengrid_api_key');
GO

INSERT INTO [org].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
	, [OrganizationId]
)
SELECT	'sender_email' [SiteKey]
		, 'Key' [Key]
		, 'dinesh.maind@smartdatainc.net' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
		, 1 [OrganizationId]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[org].[SitePreference]
					WHERE	[SiteKey] = 'sender_email');
GO

INSERT INTO [org].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
	, [OrganizationId]
)
SELECT	'email_template' [SiteKey]
		, 'Key' [Key]
		, '<table cellpadding="5" cellspacing="0">
	<tbody>
		<tr>
			<td>
				<img src="{{application_logo}}" alt="application_logo" />
				<hr />
			</td>
		</tr>
		<tr>
			<td>
				{{email_contents}}
			</td>
		</tr>
		<tr>
			<td>
				Thanks &amp; Regards, <br />
				Agency Support Team
			</td>
		</tr>
	</tbody>
</table>' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
		, 1 [OrganizationId]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[org].[SitePreference]
					WHERE	[SiteKey] = 'email_template');
GO

INSERT INTO [org].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
	, [OrganizationId]
)
SELECT	'aws_s3_options' [SiteKey]
		, 'AccessKey' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
		, 1 [OrganizationId]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[org].[SitePreference]
					WHERE	[SiteKey] = 'aws_s3_options'
							AND [Key] = 'AccessKey');
GO

INSERT INTO [org].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
	, [OrganizationId]
)
SELECT	'aws_s3_options' [SiteKey]
		, 'SecretKey' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
		, 1 [OrganizationId]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[org].[SitePreference]
					WHERE	[SiteKey] = 'aws_s3_options'
							AND [Key] = 'SecretKey');
GO

INSERT INTO [org].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
	, [OrganizationId]
)
SELECT	'aws_s3_options' [SiteKey]
		, 'RegionName' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
		, 1 [OrganizationId]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[org].[SitePreference]
					WHERE	[SiteKey] = 'aws_s3_options'
							AND [Key] = 'RegionName');
GO

INSERT INTO [org].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
	, [OrganizationId]
)
SELECT	'aws_s3_options' [SiteKey]
		, 'BucketName' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
		, 1 [OrganizationId]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[org].[SitePreference]
					WHERE	[SiteKey] = 'aws_s3_options'
							AND [Key] = 'BucketName');
GO

INSERT INTO [org].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
	, [OrganizationId]
)
SELECT	'open_tok_options' [SiteKey]
		, 'APIKey' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
		, 1 [OrganizationId]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[org].[SitePreference]
					WHERE	[SiteKey] = 'open_tok_options'
							AND [Key] = 'APIKey');
GO

INSERT INTO [org].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
	, [OrganizationId]
)
SELECT	'open_tok_options' [SiteKey]
		, 'APISecret' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
		, 1 [OrganizationId]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[org].[SitePreference]
					WHERE	[SiteKey] = 'open_tok_options'
							AND [Key] = 'APISecret');
GO

INSERT INTO [org].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
	, [OrganizationId]
)
SELECT	'open_tok_options' [SiteKey]
		, 'APIUrl' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
		, 1 [OrganizationId]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[org].[SitePreference]
					WHERE	[SiteKey] = 'open_tok_options'
							AND [Key] = 'APIUrl');
GO