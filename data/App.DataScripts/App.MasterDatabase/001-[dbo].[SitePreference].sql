INSERT INTO [dbo].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedBy]
	, [CreatedOn]	
)
SELECT	'application_logo' [SiteKey]
		, 'Key' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, 1 [CreatedBy]
		, GETUTCDATE() [CreatedOn]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[dbo].[SitePreference]
					WHERE	[SiteKey] = 'application_logo');
GO

INSERT INTO [dbo].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
)
SELECT	'application_primary_color' [SiteKey]
		, 'Key' [Key]
		, '#0018A4' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[dbo].[SitePreference]
					WHERE	[SiteKey] = 'application_primary_color');
GO

INSERT INTO [dbo].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
)
SELECT	'application_title' [SiteKey]
		, 'Key' [Key]
		, 'Application Title' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[dbo].[SitePreference]
					WHERE	[SiteKey] = 'application_title');
GO

INSERT INTO [dbo].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
)
SELECT	'application_favicon' [SiteKey]
		, 'Key' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[dbo].[SitePreference]
					WHERE	[SiteKey] = 'application_favicon');
GO

INSERT INTO [dbo].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
)
SELECT	'sengrid_api_key' [SiteKey]
		, 'Key' [Key]
		, 'YOUR_API_KEY' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[dbo].[SitePreference]
					WHERE	[SiteKey] = 'sengrid_api_key');
GO

INSERT INTO [dbo].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
)
SELECT	'sender_email' [SiteKey]
		, 'Key' [Key]
		, 'dinesh.maind@smartdatainc.net' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[dbo].[SitePreference]
					WHERE	[SiteKey] = 'sender_email');
GO

INSERT INTO [dbo].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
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
				Super Support Team
			</td>
		</tr>
	</tbody>
</table>' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[dbo].[SitePreference]
					WHERE	[SiteKey] = 'email_template');
GO

INSERT INTO [dbo].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
)
SELECT	'aws_s3_options' [SiteKey]
		, 'AccessKey' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[dbo].[SitePreference]
					WHERE	[SiteKey] = 'aws_s3_options'
							AND [Key] = 'AccessKey');
GO

INSERT INTO [dbo].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
)
SELECT	'aws_s3_options' [SiteKey]
		, 'SecretKey' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[dbo].[SitePreference]
					WHERE	[SiteKey] = 'aws_s3_options'
							AND [Key] = 'SecretKey');
GO

INSERT INTO [dbo].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
)
SELECT	'aws_s3_options' [SiteKey]
		, 'RegionName' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[dbo].[SitePreference]
					WHERE	[SiteKey] = 'aws_s3_options'
							AND [Key] = 'RegionName');
GO

INSERT INTO [dbo].[SitePreference]
(
	[SiteKey]
	, [Key]
	, [Value]
	, [IsActive]
	, [IsDeleted]
	, [CreatedOn]
	, [CreatedBy]
)
SELECT	'aws_s3_options' [SiteKey]
		, 'BucketName' [Key]
		, '' [Value]
		, 1 [IsActive]
		, 0 [IsDeleted]
		, GETUTCDATE() [CreatedOn]
		, 1 [CreatedBy]
WHERE	NOT EXISTS (SELECT TOP 1 1
					FROM	[dbo].[SitePreference]
					WHERE	[SiteKey] = 'aws_s3_options'
							AND [Key] = 'BucketName');
GO