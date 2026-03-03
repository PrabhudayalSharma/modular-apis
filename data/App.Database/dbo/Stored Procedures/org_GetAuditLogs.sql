CREATE          PROCEDURE [dbo].[org_GetAuditLogs]        
(            
    @OrganizationId INT = NULL,            
    @PageNumber INT = 1,            
    @PageSize INT = 10,            
    @SortColumn VARCHAR(50) = '',            
    @SortOrder VARCHAR(5) = '',            
    @SearchText VARCHAR(5) = ''            
)            
AS            
BEGIN            
SET NOCOUNT ON;            
DECLARE @TotalRecords INT;            
SET @TotalRecords = (            
        SELECT COUNT(AL.AuditLogsId)            
        FROM org.AuditLogs AL            
        LEFT JOIN org.AuditLogColumn ALC            
            ON AL.AuditLogColumnId = ALC.AuditLogColumnId            
        LEFT JOIN org.AuditLogTable ALT            
            ON ALC.AuditLogTableId = ALT.AuditLogTableId            
        LEFT JOIN pat.ClientInfo Pt            
            ON Pt.ClientId = AL.CreatedBy            
        LEFT JOIN org.[User] U            
            ON AL.CreatedBy = U.UserId            
        LEFT JOIN org.Roles R            
            ON U.RoleId = R.RoleId            
        WHERE            
          U.OrganizationID = @OrganizationId            
          AND (            
              AL.Action LIKE '%' + @SearchText + '%'            
              OR ALC.ColumnName LIKE '%' + @SearchText + '%'            
              OR AL.ScreenName LIKE '%' + @SearchText + '%'            
              OR Pt.FirstName LIKE '%' + @SearchText + '%'            
              OR @SearchText = ''            
          )            
);            
            
    SELECT            
    U.FirstName,             
    U.LastName,
	U.Email,
    R.RoleName,                         
    AL.AuditLogsId AS AuditLogsId,            
    ISNULL(AL.OldValue, '--') AS OldValue,            
    ISNULL(AL.NewValue, '--') AS NewValue,            
    AL.Action AS Action,            
    AL.ScreenName AS ScreenName,            
    AL.CreatedOn AS LogDate,            
    ISNULL(ALC.ColumnName, '') AS ColumnName,            
    ISNULL(ALT.TableName, '') AS TableName,            
    U.LastLoggedinTime,            
    U.LastLoggedoutTime,            
    AL.IPAddress AS IPAddress,            
    U.OrganizationID,            
    Pt.UserId  , 
	mst.FullName as UserTimeZone,
    @TotalRecords AS TotalRecords            
FROM             
    org.AuditLogs AL            
LEFT JOIN             
    org.AuditLogColumn ALC             
    ON AL.AuditLogColumnId = ALC.AuditLogColumnId            
LEFT JOIN             
    org.AuditLogTable ALT             
    ON ALC.AuditLogTableId = ALT.AuditLogTableId            
LEFT JOIN             
     pat.ClientInfo Pt            
     ON pt.ClientId = al.createdby            
LEFT JOIN             
    org.[User] U             
    ON AL.CreatedBy = U.UserId
LEFT JOIN             
    mst.MasterTimeZone mst             
    ON mst.ShortName = U.UserTimeZone
LEFT JOIN             
    org.Roles R             
    ON U.RoleId = R.RoleId            
WHERE             
    U.OrganizationID = @OrganizationId  
           
      AND (            
           (al.Action LIKE '%' + @SearchText + '%')            
          OR (alc.columnname LIKE '%' + @SearchText + '%')            
          OR (al.screenname LIKE '%' + @SearchText + '%')            
          OR (@SearchText = '')            
      )            
     ORDER BY   
     
 (CASE WHEN LOWER(@SortColumn) = 'oldValue' AND @sortorder = 'asc' THEN Al.oldvalue END  ) ASC ,        
    (CASE WHEN LOWER(@SortColumn) = 'oldValue'   AND @sortorder = 'desc' THEN Al.oldvalue  END  ) DESC  ,         
    (CASE WHEN LOWER(@SortColumn) = 'newValue' AND @sortorder = 'asc' THEN Al.newvalue  END  ) ASC ,        
    (CASE WHEN LOWER(@SortColumn) = 'newValue' AND @sortorder = 'desc'  THEN Al.newvalue  END ) DESC  ,         
    (CASE WHEN LOWER(@SortColumn) = 'screenName' AND @sortorder = 'asc' THEN Al.screenname  END ) ASC ,        
    (CASE WHEN LOWER(@SortColumn) = 'screenName' AND @sortorder = 'desc' THEN Al.screenname  END ) DESC,    
    (CASE WHEN LOWER(@SortColumn) = 'action' AND @sortorder = 'asc' THEN Al.action  END ) ASC ,        
    (CASE WHEN LOWER(@SortColumn) = 'action' AND @sortorder = 'desc' THEN Al.action  END ) DESC,   
    (CASE WHEN LOWER(@SortColumn) = 'columnname' AND @sortorder = 'asc' THEN ALC.columnname  END ) ASC ,        
    (CASE WHEN LOWER(@SortColumn) = 'columnname' AND @sortorder = 'desc' THEN ALC.columnname  END ) DESC,   
    (CASE WHEN LOWER(@SortColumn) = 'logdate' AND @sortorder = 'asc' THEN Al.createdon  END ) ASC ,        
    (CASE WHEN LOWER(@SortColumn) = 'logdate' AND @sortorder = 'desc' THEN Al.createdon  END ) DESC,
	(CASE WHEN LOWER(@SortColumn) = 'AuditLogsId' AND @sortorder = 'desc' THEN AL.AuditLogsId  END ) DESC
     
    OFFSET @PageSize * (@PageNumber - 1) ROWS            
    FETCH NEXT @PageSize ROWS ONLY            
    OPTION (RECOMPILE);            
END;