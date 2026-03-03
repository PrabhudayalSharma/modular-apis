CREATE   PROCEDURE [dbo].[usp_admGetAppointmentTypeList]
(
	@PageNumber INT = 1,
    @PageSize INT = 10,
    @SortColumn VARCHAR(50) = '',
    @SortOrder VARCHAR(5) = '',
    @SearchText VARCHAR(5) = ''
)
AS
BEGIN
	SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');
	SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), 'AppointmentTypeName');
	SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');

	SELECT	t.[AppointmentTypeId]
			, t.[AppointmentTypeName]
			, t.[CreatedBy]
			, t.[CreatedOn]
			, t.[CreatedIpAddress]
			, t.[LastModifiedBy]
			, t.[LastModifiedOn]
			, t.[LastModifiedIpAddress]
			, t.[IsActive]
			, t.[IsDeleted]
			, t.[DeletedBy]
			, t.[DeletedOn]
			, t.[DeletedIpAddress]
			, t.[OrganizationId]
			, COUNT(	CASE WHEN ISNULL(t.[IsActive], 1) = 1
									AND ISNULL(t.[IsDeleted], 0) = 0
						THEN 1 ELSE NULL END
					) OVER () AS [TotalRecords]
	FROM	[mst].[MasterAppointmentType] t
	WHERE	ISNULL(t.[IsActive], 1) = 1
			AND ISNULL(t.[IsDeleted], 0) = 0
			AND (
				@SearchText = ''
				OR (
					@SearchText <> ''
					AND (
						t.[AppointmentTypeId] LIKE '%' + @SearchText + '%'
						OR t.[AppointmentTypeName] LIKE '%' + @SearchText + '%'
					)
				)
			)
	ORDER BY
		(CASE WHEN @SortColumn = 'AppointmentTypeId' AND @SortOrder = 'ASC' THEN t.[AppointmentTypeId] END) ASC,
		(CASE WHEN @SortColumn = 'AppointmentTypeId' AND @SortOrder = 'DESC' THEN t.[AppointmentTypeId] END) DESC,
		(CASE WHEN @SortColumn = 'AppointmentTypeName' AND @SortOrder = 'ASC' THEN t.[AppointmentTypeName] END) ASC,
		(CASE WHEN @SortColumn = 'AppointmentTypeName' AND @SortOrder = 'DESC' THEN t.[AppointmentTypeName] END) DESC
	OFFSET @PageSize * (@PageNumber - 1) ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END