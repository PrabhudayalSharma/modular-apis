--USE [CatalystBehvMaster]
--sp_helptext  adm_GetAuditLogs 1,1,50,'auditlogsid','desc'



CREATE        PROCEDURE [dbo].[adm_GetAuditLogs]    
(            
    @PageNumber INT = 1,        
    @PageSize INT = 10,        
    @SortColumn VARCHAR(50) = '',        
    @SortOrder VARCHAR(50) = '',        
    @SearchText VARCHAR(100) = ''        
)        
AS        
BEGIN        
SET NOCOUNT ON;        
DECLARE @TotalRecords INT;   
  
SET @TotalRecords = (    
  
        SELECT COUNT(AL.AuditLogsId)        
        FROM dbo.AuditLogs AL        
        LEFT JOIN dbo.AuditLogColumn ALC        
            ON AL.AuditLogColumnId = ALC.AuditLogColumnId        
        LEFT JOIN dbo.AuditLogTable ALT        
            ON ALC.AuditLogTableId = ALT.AuditLogTableId        
        LEFT JOIN dbo.SuperAdmin Pt        
            ON Pt.SuperAdminLoginId = AL.CreatedBy        
              
        WHERE   
  --Pt.isLoggedin != 1  OR Pt.IsLoggedIn IS NULL   AND                  
           (        
              AL.Action LIKE '%' + @SearchText + '%'        
              OR ALC.ColumnName LIKE '%' + @SearchText + '%'        
              OR AL.ScreenName LIKE '%' + @SearchText + '%'        
              OR Pt.FirstName LIKE '%' + @SearchText + '%'        
              OR @SearchText = ''        
          )       
);        
        
    SELECT        
    Pt.FirstName,         
    Pt.LastName,             
    Pt.Email,        
    AL.AuditLogsId AS AuditLogsId,        
    ISNULL(AL.OldValue, '--') AS OldValue,        
    ISNULL(AL.NewValue, '--') AS NewValue,        
    AL.Action AS Action,        
    AL.ScreenName AS ScreenName,        
    AL.CreatedOn AS LogDate,        
    ISNULL(ALC.ColumnName, '') AS ColumnName,        
    ISNULL(ALT.TableName, '') AS TableName,        
    Pt.LastLoggedinTime,        
    Pt.LastLoggedoutTime,        
    AL.IPAddress AS IPAddress,             
    Pt.SuperAdminLoginId ,      
 Pt.IsLoggedIn  ,   
    @TotalRecords AS TotalRecords        
FROM         
    CatalystBehvMaster.dbo.AuditLogs AL        
LEFT JOIN         
    CatalystBehvMaster.dbo.AuditLogColumn ALC         
    ON AL.AuditLogColumnId = ALC.AuditLogColumnId        
LEFT JOIN         
    CatalystBehvMaster.dbo.AuditLogTable ALT         
    ON ALC.AuditLogTableId = ALT.AuditLogTableId        
LEFT JOIN         
     CatalystBehvMaster.dbo.SuperAdmin Pt        
     ON pt.SuperAdminLoginId = al.createdby        
        
WHERE         
   --Pt.IsLoggedIn != 1 OR Pt.IsLoggedIn IS NULL AND     
       (        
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
    (CASE WHEN LOWER(@SortColumn) = 'logDate' AND @sortorder = 'asc' THEN Al.createdon  END ) ASC ,        
    (CASE WHEN LOWER(@SortColumn) = 'logDate' AND @sortorder = 'desc' THEN Al.createdon  END ) DESC  ,  
  (CASE WHEN LOWER(@SortColumn) = 'AuditLogsId' AND @sortorder = 'desc' THEN AL.AuditLogsId  END ) DESC 

    OFFSET @PageSize * (@PageNumber - 1) ROWS        
    FETCH NEXT @PageSize ROWS ONLY        
    OPTION (RECOMPILE);        
END;