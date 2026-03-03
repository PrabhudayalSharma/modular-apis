CREATE   PROCEDURE [dbo].[usp_admSaveAuditLogJson]
(
	@TableSchema NVARCHAR(300) = N'pat'
	, @TableName NVARCHAR(MAX) = N'ClientContactInfo'
	, @OldJsonData NVARCHAR(MAX) = '[]'
	, @NewJsonData NVARCHAR(MAX) = '[]'
	, @Action NVARCHAR(MAX) = N'Modify'
	, @UserId INT = 0
	, @IpAddress nvarchar(MAX) = ''
	, @ScreenName nvarchar(MAX) = ''
)
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @BatchHistId NVARCHAR(MAX) = NEWID();
	DECLARE @BatchDate DATETIME2 = GETUTCDATE();

	-- Populating audit log tables
	INSERT INTO [org].[AuditLogTable]
	(
		[TableName]
		, [CreatedOn]
		, [CreatedBy]
		, [CreatedIpAddress]
		, [IsActive]
		, [IsDeleted]
	)
	SELECT	'[' + @TableSchema + '].[' + @TableName + ']' [TableName]
			, @BatchDate [CreatedOn]
			, @UserId [CreatedBy]
			, @IpAddress [CreatedIpAddress]
			, 1 [IsActive]
			, 0 [IsDeleted]
	WHERE	NOT EXISTS (
				SELECT	TOP 1 1
				FROM	[org].[AuditLogTable] x
				WHERE	x.[TableName] = '[' + @TableSchema + '].[' + @TableName + ']'
						AND x.[IsActive] = 1
						AND x.[IsDeleted] = 0
			);

	-- Populating audit log columns
	INSERT INTO [org].[AuditLogColumn]
	(
		[ColumnName]
		, [AuditLogTableId]
		, [CreatedOn]
		, [CreatedBy]
		, [CreatedIpAddress]
		, [IsActive]
		, [IsDeleted]
	)
	SELECT	isc.[COLUMN_NAME] [ColumnName]
			, x.[AuditLogTableId] [AuditLogTableId]
			, @BatchDate [CreatedOn]
			, @UserId [CreatedBy]
			, @IpAddress [CreatedIpAddress]
			, 1 [IsActive]
			, 0 [IsDeleted]
	FROM	INFORMATION_SCHEMA.COLUMNS isc
			JOIN [org].[AuditLogTable] x
				ON '[' + isc.[TABLE_SCHEMA] + '].[' + isc.[TABLE_NAME] + ']' = x.[TableName]
	WHERE	NOT EXISTS
			(
				SELECT	TOP 1 1
				FROM	[org].[AuditLogColumn] y
				WHERE	x.[AuditLogTableId] = y.[AuditLogTableId]
						AND y.[IsActive] = 1
						AND y.[IsDeleted] = 0
			)
	ORDER BY isc.[ORDINAL_POSITION];

	-- Peforming audit log
	INSERT INTO [org].[AuditLogs]
	(
		[OldValue]
		, [NewValue]
		, [Action]
		, [AuditLogColumnId]
		, [TablePkId]
		, [CreatedBy]
		, [CreatedOn]
		, [ScreenName]
		, [IPAddress]
		, [CreatedIpAddress]
		, [IsActive]
		, [IsDeleted]
		, [ParentInfo]
	)
	SELECT	t1.[Value] [OldValue]
			, t2.[Value] [NewValue]
			, @Action [Action]
			, x1.[AuditLogColumnId]
			, t1.[PrimaryKeyId] [TablePkId]
			, @UserId [CreatedBy]
			, @BatchDate [CreatedOn]
			, @ScreenName [ScreenName]
			, @IpAddress [IPAddress]
			, @IpAddress [CreatedIpAddress]
			, 1 [IsActive]
			, 0 [IsDeleted]
			, @BatchHistId [ParentInfo]
	FROM	OPENJSON(@OldJsonData) WITH 
			(
				[PrimaryKeyId] INT '$.PrimaryKeyId',
				[ColumnName] NVARCHAR(MAX) '$.ColumnName',
				[Value] NVARCHAR(MAX) '$.Value'
			) t1
			JOIN OPENJSON(@NewJsonData) WITH 
			(
				[PrimaryKeyId] INT '$.PrimaryKeyId',
				[ColumnName] NVARCHAR(MAX) '$.ColumnName',
				[Value] NVARCHAR(MAX) '$.Value'
			) t2
			ON t1.[PrimaryKeyId] = t2.[PrimaryKeyId]
				AND t1.[ColumnName] = t2.[ColumnName]
				AND t1.[Value] <> t2.[Value]
			OUTER APPLY
			(
				SELECT	TOP 1 y.[AuditLogColumnId]
				FROM	[org].[AuditLogTable] x
						JOIN [org].[AuditLogColumn] y
							ON x.[AuditLogTableId] = y.[AuditLogTableId]
								AND y.[IsActive] = 1
								AND y.[IsDeleted] = 0
				WHERE	x.[TableName] = '[' + @TableSchema + '].[' + @TableName + ']'
						AND x.[IsActive] = 1
						AND x.[IsDeleted] = 0
						AND y.[ColumnName] = t1.[ColumnName]
			) x1;

	INSERT INTO [org].[UpdateHistory]
	(
		[TablePkId]
		, [TableName]
		, [ColumnName]
		, [OldValue]
		, [NewValue]
		, [Remarks]
		, [HistBatchId]
		, [CreatedBy]
		, [CreatedOn]
		, [CreatedIpAddress]
		, [IsActive]
		, [IsDeleted]
	)
	SELECT	t1.[PrimaryKeyId] [TablePkId]
			, '[' + @TableSchema + '].[' + @TableName + ']' [TableName]
			, t1.[ColumnName]
			, t1.[Value] [OldValue]
			, t2.[Value] [NewValue]
			, @Action [Remarks]
			, @BatchHistId [HistBatchId]
			, @UserId [CreatedBy]
			, @BatchDate [CreatedOn]
			, @IpAddress [CreatedIpAddress]
			, 1 [IsActive]
			, 0 [IsDeleted]
	FROM	OPENJSON(@OldJsonData) WITH 
			(
				[PrimaryKeyId] INT '$.PrimaryKeyId',
				[ColumnName] NVARCHAR(MAX) '$.ColumnName',
				[Value] NVARCHAR(MAX) '$.Value'
			) t1
			JOIN OPENJSON(@NewJsonData) WITH 
			(
				[PrimaryKeyId] INT '$.PrimaryKeyId',
				[ColumnName] NVARCHAR(MAX) '$.ColumnName',
				[Value] NVARCHAR(MAX) '$.Value'
			) t2
			ON t1.[PrimaryKeyId] = t2.[PrimaryKeyId]
				AND t1.[ColumnName] = t2.[ColumnName]
				AND t1.[Value] <> t2.[Value];
END