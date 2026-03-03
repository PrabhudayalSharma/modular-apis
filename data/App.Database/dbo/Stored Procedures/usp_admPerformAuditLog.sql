CREATE   PROCEDURE [dbo].[usp_admPerformAuditLog]
(
	@user_id INT = 0
	, @ip_address nvarchar(MAX) = ''
	, @screen_name nvarchar(MAX) = ''
	, @xml_data XML = ''
	
)
AS
BEGIN
	SET NOCOUNT ON;
	declare @OrganizationId int=0
	,@userType int=0

	select @OrganizationId=OrganizationId ,@userType=roleid from org.[user] where userid=@user_id


	DECLARE @batch_date DATETIME2 = GETUTCDATE();

	DROP TABLE IF EXISTS #tmp_UpdateHistory;

	CREATE TABLE #tmp_UpdateHistory
	(
		[ID] int identity(1, 1)
		, [TablePkId] INT
		, [TableName] nvarchar(MAX)
		, [ColumnName] nvarchar(MAX)
		, [OldValue] nvarchar(MAX)
		, [NewValue] nvarchar(MAX)
		, [Remarks] nvarchar(MAX)
		, [HistBatchId] nvarchar(MAX)
		, OrganizationId nvarchar(MAX)
		,ClientId nvarchar(MAX)
	);

	BEGIN TRY
		-- Populating audit log history
		INSERT INTO #tmp_UpdateHistory
		(
			[TablePkId]
			, [TableName]
			, [ColumnName]
			, [OldValue]
			, [NewValue]
			, [HistBatchId]
			, [Remarks]		
			,ClientId
		)
		SELECT	REPLACE(t.n.value('TablePkId[1]', 'nvarchar(MAX)'), '''', '') AS [TablePkId]
				, REPLACE(t.n.value('TableName[1]', 'nvarchar(MAX)'), '''', '') AS [TableName]
				, REPLACE(t.n.value('PropertyName[1]', 'nvarchar(MAX)'), '''', '') AS [PropertyName]
				, REPLACE(t.n.value('OldValue[1]', 'nvarchar(MAX)'), '''', '') AS [OldValue]
				, REPLACE(t.n.value('NewValue[1]', 'nvarchar(MAX)'), '''', '') AS [NewValue]
				, REPLACE(t.n.value('HistBatchId[1]', 'nvarchar(MAX)'), '''', '') AS [HistBatchId]
				, REPLACE(t.n.value('Mode[1]', 'nvarchar(MAX)'), '''', '') AS [Mode]				
					, REPLACE(t.n.value('ClientId[1]', 'nvarchar(MAX)'), '''', '') AS ClientId
		FROM	@xml_data.nodes('/ArrayOfPropertyDifferenceDto/PropertyDifferenceDto') as t(n);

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
		SELECT	DISTINCT [TableName]
				, @batch_date [CreatedOn]
				, @user_id [CreatedBy]
				, @ip_address [CreatedIpAddress]
				, 1 [IsActive]
				, 0 [IsDeleted]
		FROM	#tmp_UpdateHistory t
		WHERE	NOT EXISTS (
					SELECT	TOP 1 1
					FROM	[org].[AuditLogTable] x
					WHERE	x.[TableName] = t.[TableName]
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
				, @batch_date [CreatedOn]
				, @user_id [CreatedBy]
				, @ip_address [CreatedIpAddress]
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
		ORDER BY isc.[ORDINAL_POSITION]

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
			,ClientId		
			,OrganizationID
			,usertype
		)
		SELECT	t.[OldValue]
				, t.[NewValue]
				, t.[Remarks] [Action]
				, x1.[AuditLogColumnId]
				, t.[TablePkId]
				, @user_id [CreatedBy]
				, @batch_date [CreatedOn]
				, @screen_name [ScreenName]
				, @ip_address [IPAddress]
				, @ip_address [CreatedIpAddress]
				, 1 [IsActive]
				, 0 [IsDeleted]
				, t.[HistBatchId] [ParentInfo]
				,t.ClientId		
				,@OrganizationId
                 ,@userType
		FROM	#tmp_UpdateHistory t
				OUTER APPLY
				(
					SELECT	TOP 1 y.[AuditLogColumnId]
					FROM	[org].[AuditLogTable] x
							JOIN [org].[AuditLogColumn] y
								ON x.[AuditLogTableId] = y.[AuditLogTableId]
									AND y.[IsActive] = 1
									AND y.[IsDeleted] = 0
					WHERE	t.[TableName] = x.[TableName]
							AND x.[IsActive] = 1
							AND x.[IsDeleted] = 0
							AND y.[ColumnName] = t.[ColumnName]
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
		SELECT	t.[TablePkId]
				, t.[TableName]
				, t.[ColumnName]
				, t.[OldValue]
				, t.[NewValue]
				, t.[Remarks]
				, t.[HistBatchId]
				, @user_id [CreatedBy]
				, @batch_date [CreatedOn]
				, @ip_address [CreatedIpAddress]
				, 1 [IsActive]
				, 0 [IsDeleted]
		FROM	#tmp_UpdateHistory t;

		SELECT	CAST(1 AS BIT) [IsSuccess]
				, 'Log added successfully' [Message]
	END TRY
	BEGIN CATCH
		SELECT	CAST(0 AS BIT) [IsSuccess]
				, ERROR_MESSAGE() [Message]
	END CATCH

	DROP TABLE IF EXISTS #tmp_UpdateHistory;
END