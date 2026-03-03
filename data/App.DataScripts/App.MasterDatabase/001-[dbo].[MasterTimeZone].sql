INSERT INTO [dbo].[MasterTimeZone]
(
	[FullName]
	, [ShortName]
	, [StandardTimeOffset]
	, [DayLightSavingTimeOffset]
	, [CreatedBy]
	, [CreatedOn]
	, [IsActive]
	, [IsDeleted]
)
SELECT	'Central Standard Time' [FullName]
		, 'CST' [ShortName]
		, -360 [StandardTimeOffset]
		, -300 [DayLightSavingTimeOffset]
		, 1 [CreatedBy]
		, GETUTCDATE() [CreatedOn]
		, 1 [IsActive]
		, 0 [IsDeleted]
WHERE	NOT EXISTS (
			SELECT	TOP 1 1
			FROM	[dbo].[MasterTimeZone] x
			WHERE	x.[ShortName] = 'CST'
		)
GO

INSERT INTO [dbo].[MasterTimeZone]
(
	[FullName]
	, [ShortName]
	, [StandardTimeOffset]
	, [DayLightSavingTimeOffset]
	, [CreatedBy]
	, [CreatedOn]
	, [IsActive]
	, [IsDeleted]
)
SELECT	'Eastern Standard Time' [FullName]
		, 'EST' [ShortName]
		, -300 [StandardTimeOffset]
		, -240 [DayLightSavingTimeOffset]
		, 1 [CreatedBy]
		, GETUTCDATE() [CreatedOn]
		, 1 [IsActive]
		, 0 [IsDeleted]
WHERE	NOT EXISTS (
			SELECT	TOP 1 1
			FROM	[dbo].[MasterTimeZone] x
			WHERE	x.[ShortName] = 'EST'
		)
GO

INSERT INTO [dbo].[MasterTimeZone]
(
	[FullName]
	, [ShortName]
	, [StandardTimeOffset]
	, [DayLightSavingTimeOffset]
	, [CreatedBy]
	, [CreatedOn]
	, [IsActive]
	, [IsDeleted]
)
SELECT	'Mountain Standard Time' [FullName]
		, 'MST' [ShortName]
		, -420 [StandardTimeOffset]
		, -360 [DayLightSavingTimeOffset]
		, 1 [CreatedBy]
		, GETUTCDATE() [CreatedOn]
		, 1 [IsActive]
		, 0 [IsDeleted]
WHERE	NOT EXISTS (
			SELECT	TOP 1 1
			FROM	[dbo].[MasterTimeZone] x
			WHERE	x.[ShortName] = 'MST'
		)
GO
INSERT INTO [dbo].[MasterTimeZone]
(
	[FullName]
	, [ShortName]
	, [StandardTimeOffset]
	, [DayLightSavingTimeOffset]
	, [CreatedBy]
	, [CreatedOn]
	, [IsActive]
	, [IsDeleted]
)
SELECT	'Pacific Standard Time' [FullName]
		, 'PST' [ShortName]
		, -480 [StandardTimeOffset]
		, -420 [DayLightSavingTimeOffset]
		, 1 [CreatedBy]
		, GETUTCDATE() [CreatedOn]
		, 1 [IsActive]
		, 0 [IsDeleted]
WHERE	NOT EXISTS (
			SELECT	TOP 1 1
			FROM	[dbo].[MasterTimeZone] x
			WHERE	x.[ShortName] = 'PST'
		)
GO