CREATE   PROCEDURE [dbo].[usp_utilGetFormFields]
(
	@table_schema VARCHAR(100) = 'dbo'
	, @table_name VARCHAR(100) = 'OrganizationRequest'
)
AS
BEGIN
	DECLARE @template_value VARCHAR(MAX)
		= '<div class="col-md-4"><mat-form-field class="w-100"><mat-label>{{title}}</mat-label>{{control}}<mat-error matErrorMessages></mat-error></mat-form-field></div>';

	DECLARE @tbl_types TABLE
	(
		[DATA_TYPE] VARCHAR(500)
		, [PLACE_VALUE] VARCHAR(500)
		, [PLACE_CONTROL] VARCHAR(500)
		, [PLACE_DATA_TYPE] VARCHAR(500)
	);

	INSERT INTO @tbl_types
	SELECT 'bit' [DATA_TYPE], 'false' [PLACE_VALUE], '<input type="text" matInput placeholder="{{title}}" formControlName="{{field}}" />' [PLACE_CONTROL], 'boolean' [PLACE_DATA_TYPE]
	UNION SELECT 'datetime2' [DATA_TYPE], 'null' [PLACE_VALUE], '<input type="text" matInput placeholder="{{title}}" formControlName="{{field}}" />' [PLACE_CONTROL], 'string' [PLACE_DATA_TYPE]
	UNION SELECT 'decimal' [DATA_TYPE], '0' [PLACE_VALUE], '<input type="number" matInput placeholder="{{title}}" formControlName="{{field}}" />' [PLACE_CONTROL], 'number' [PLACE_DATA_TYPE]
	UNION SELECT 'float' [DATA_TYPE], '0' [PLACE_VALUE], '<input type="number" matInput placeholder="{{title}}" formControlName="{{field}}" />' [PLACE_CONTROL], 'number' [PLACE_DATA_TYPE]
	UNION SELECT 'int' [DATA_TYPE], '0' [PLACE_VALUE], '<input type="number" matInput placeholder="{{title}}" formControlName="{{field}}" />' [PLACE_CONTROL], 'number' [PLACE_DATA_TYPE]
	UNION SELECT 'nvarchar' [DATA_TYPE], '''''' [PLACE_VALUE], '<input type="text" matInput placeholder="{{title}}" formControlName="{{field}}" />' [PLACE_CONTROL], 'string' [PLACE_DATA_TYPE]
	UNION SELECT 'uniqueidentifier' [DATA_TYPE], '''''' [PLACE_VALUE], '<input type="text" matInput placeholder="{{title}}" formControlName="{{field}}" />' [PLACE_CONTROL], 'string' [PLACE_DATA_TYPE]
	UNION SELECT 'varbinary' [DATA_TYPE], 'null' [PLACE_VALUE], '<input type="text" matInput placeholder="{{title}}" formControlName="{{field}}" />' [PLACE_CONTROL], 'string' [PLACE_DATA_TYPE]
	UNION SELECT 'varchar' [DATA_TYPE], '''''' [PLACE_VALUE], '<input type="text" matInput placeholder="{{title}}" formControlName="{{field}}" />' [PLACE_CONTROL], 'string' [PLACE_DATA_TYPE]

	--select * from @tbl_types;

	DECLARE @tbl_columns TABLE
	(
		[id] int identity(1, 1)
		, [COLUMN_NAME] VARCHAR(500)
		, [DATA_TYPE] VARCHAR(500)
		, [IS_NULLABLE] VARCHAR(500)
		, [DisplayColumn] VARCHAR(500)
		, [ORDINAL_POSITION] INT
	);

	INSERT INTO @tbl_columns
	(
		[COLUMN_NAME]
		, [DATA_TYPE]
		, [IS_NULLABLE]
		, [DisplayColumn]
		, [ORDINAL_POSITION]
	)
	SELECT	isc.[COLUMN_NAME]
			, isc.[DATA_TYPE]
			, isc.[IS_NULLABLE]
			, CONCAT(
				LOWER(SUBSTRING(isc.[COLUMN_NAME], 1, 1)),
				SUBSTRING(isc.[COLUMN_NAME], 2, LEN(isc.[COLUMN_NAME]))
			) [q]
			, isc.[ORDINAL_POSITION]
			--, isc.*
	FROM	INFORMATION_SCHEMA.COLUMNS isc
	WHERE	isc.[TABLE_SCHEMA] = @table_schema
			AND isc.[TABLE_NAME] = @table_name
			AND isc.[COLUMN_NAME] NOT IN(
				'CreatedBy'
				, 'CreatedOn'
				, 'CreatedIpAddress'
				, 'LastModifiedBy'
				, 'LastModifiedOn'
				, 'LastModifiedIpAddress'
				, 'IsActive'
				, 'IsDeleted'
				, 'DeletedBy'
				, 'DeletedOn'
				, 'DeletedIpAddress'
				, 'ConnectionString'
				, 'Guid'
				, 'UpdatedBy'
				, 'UpdatedDate'
				, 'CreatedDate'
				, 'DeletedDate'
				, 'organizationId'
			);

	SELECT	t.*
			, t.[DisplayColumn] + ': [' 
			+ ISNULL(y.[PLACE_VALUE], 'null')
			+ CASE WHEN t.IS_NULLABLE = 'NO'
			THEN ', Validators.required' ELSE '' END
			+ '],' [FormControl]
			, CASE WHEN t.[ORDINAL_POSITION] > 1
				THEN REPLACE(REPLACE(REPLACE(@template_value, '{{control}}', y.[PLACE_CONTROL]), '{{title}}', t.[COLUMN_NAME]), '{{field}}', t.[DisplayColumn])
				ELSE  '' END [FormField]
			, 'I' + @table_name + 'Dto' [InterfaceName]
			, LOWER(SUBSTRING(t.[COLUMN_NAME], 1, 1))
				+ SUBSTRING(t.[COLUMN_NAME], 2, LEN(t.[COLUMN_NAME]))
				+ '?: ' + ISNULL(y.[PLACE_DATA_TYPE], 'string')
				+ ';' [InterfaceProperty]
			, y.[PLACE_CONTROL]
	FROM	@tbl_columns t
			OUTER APPLY
			(
				SELECT	TOP 1 x1.*
				FROM	@tbl_types x1
				WHERE	t.[DATA_TYPE] = x1.[DATA_TYPE]
			) y;
END