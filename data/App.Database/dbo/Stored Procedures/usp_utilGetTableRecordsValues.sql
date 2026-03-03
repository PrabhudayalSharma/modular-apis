CREATE   PROCEDURE [dbo].[usp_utilGetTableRecordsValues]
(
	@TableSchema NVARCHAR(500) = N'pat'
	, @TableName NVARCHAR(500) = N'ClientContactInfo'
	, @PrimaryKeyIds NVARCHAR(MAX) = '1,6,7'
	, @JsonData  NVARCHAR(MAX) = '' OUTPUT
)
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @PrimaryKeyColumnName NVARCHAR(300) = N'';

	DECLARE @skip_columns TABLE
	(
		[column_name] NVARCHAR(MAX)
	);

	DECLARE @tblColumnData TABLE
	(
		[id] INT IDENTITY(1, 1),
		[ORDINAL_POSITION] INT,
		[Query] NVARCHAR(MAX),
		[PrimaryKeyId] INT,
		[ColumnName] NVARCHAR(MAX),
		[Value] NVARCHAR(MAX)
	);

	INSERT INTO @skip_columns VALUES('CreatedBy');
	INSERT INTO @skip_columns VALUES('CreatedOn');
	INSERT INTO @skip_columns VALUES('CreatedIpAddress');
	INSERT INTO @skip_columns VALUES('LastModifiedBy');
	INSERT INTO @skip_columns VALUES('LastModifiedOn');
	INSERT INTO @skip_columns VALUES('LastModifiedIpAddress');
	INSERT INTO @skip_columns VALUES('IsActive');
	INSERT INTO @skip_columns VALUES('IsDeleted');
	INSERT INTO @skip_columns VALUES('DeletedBy');
	INSERT INTO @skip_columns VALUES('DeletedOn');
	INSERT INTO @skip_columns VALUES('DeletedIpAddress');
	INSERT INTO @skip_columns VALUES('OrganizationId');
	INSERT INTO @skip_columns VALUES('UpdatedBy');
	INSERT INTO @skip_columns VALUES('UpdatedDate');
	INSERT INTO @skip_columns VALUES('CreatedDate');
	INSERT INTO @skip_columns VALUES('DeletedDate');
	INSERT INTO @skip_columns VALUES('VersionId');
	INSERT INTO @skip_columns VALUES('Guid');

	SELECT	@PrimaryKeyColumnName = iscX.[COLUMN_NAME]
	FROM	INFORMATION_SCHEMA.COLUMNS iscX
	WHERE	iscX.[TABLE_SCHEMA] = @TableSchema
			AND iscX.[TABLE_NAME] = @TableName
			AND iscX.[COLUMN_NAME] NOT IN
			(
				SELECT [column_name]
				FROM @skip_columns
			)
			AND iscX.[ORDINAL_POSITION] = 1;

	INSERT INTO @tblColumnData
	(
		[ORDINAL_POSITION]
		, [PrimaryKeyId]
		, [ColumnName]
		, [Query]
	)
	SELECT	iscX.[ORDINAL_POSITION]
			, x.[Item] [PrimaryKeyId]
			, iscX.[COLUMN_NAME]
			, 'SELECT @value = ISNULL(CAST('
				+ iscX.[COLUMN_NAME]
				+ ' AS NVARCHAR(MAX)), '''') FROM ['
				+ iscX.[TABLE_SCHEMA]
				+'].[' + iscX.[TABLE_NAME]
				+ '] WITH(NOLOCK) WHERE [' + @PrimaryKeyColumnName
				+ '] = @id;' [Query]
	FROM	INFORMATION_SCHEMA.COLUMNS iscX
			, [dbo].[SplitString](@PrimaryKeyIds, ',') x
	WHERE	iscX.[TABLE_SCHEMA] = @TableSchema
			AND iscX.[TABLE_NAME] = @TableName
			AND iscX.[COLUMN_NAME] NOT IN
			(
				SELECT [column_name]
				FROM @skip_columns
			)
			AND iscX.[COLUMN_NAME] <> @PrimaryKeyColumnName;

	DECLARE @RecordId INT = 0;
	DECLARE @PrimaryKeyId INT = 0;
	DECLARE @SqlCommand nvarchar(MAX) = N'';
	DECLARE @returnValue nvarchar(MAX) = N'';

	SELECT	@RecordId = MIN(t.[id])
	FROM	@tblColumnData t
	WHERE	t.[id] > @RecordId;

	WHILE @RecordId > 0
		BEGIN
			SELECT	@SqlCommand = t.[Query]
					, @PrimaryKeyId = t.[PrimaryKeyId]
			FROM	@tblColumnData t
			WHERE	t.[id] = @RecordId;
			
			SET @returnValue = N'';

			EXECUTE sp_executesql @SqlCommand
					, N'@id int, @value nvarchar(MAX) OUTPUT'
					, @id = @PrimaryKeyId
					, @value = @returnValue OUTPUT;

			UPDATE	t
			SET		t.[Value] = @returnValue
			FROM	@tblColumnData t
			WHERE	t.[id] = @RecordId;

			SET @returnValue = N'';

			SELECT	@RecordId = MIN(t.[id])
			FROM	@tblColumnData t
			WHERE	t.[id] > @RecordId;
		END

		SET @JsonData = 
		(
			SELECT	t.[PrimaryKeyId]
					, t.[ColumnName]
					, t.[Value]
					--, t.*
			FROM	@tblColumnData t
			ORDER BY t.[PrimaryKeyId]
					, t.[ORDINAL_POSITION]
			FOR JSON PATH, INCLUDE_NULL_VALUES
		);
END