CREATE      PROCEDURE [dbo].[org_GetLoginLogs]      
(   @UserId INT=NULL,   	
    @PageNumber INT = 1,      
    @PageSize INT = 1,      
    @SortColumn VARCHAR(50) = '',      
    @SortOrder VARCHAR(5) = '',      
    @SearchText VARCHAR(5) = '' 
	
)      
AS      
BEGIN      
SET NOCOUNT ON;      
DECLARE @TotalRecords INT;      
SET @TotalRecords = (      
        SELECT COUNT(Id)
		FROM org.logininfo 
		WHERE LoginUserId=@UserId
);      
      
    SELECT    
    Id,
	LoginUserId,
	LoginUserName,
	LoginStatus,
	LoginTime,
	LogoutTime,
	CreatedOn ,  
    @TotalRecords AS TotalRecords    
FROM     
   org.logininfo 
WHERE       
     LoginUserId=@UserId
	 AND
      ((LoginUserName LIKE '%' + @SearchText + '%')    
          OR (LoginStatus LIKE '%' + @SearchText + '%')                  
          OR (@SearchText = '') )   
          
    ORDER BY 
	(CASE WHEN LOWER(@SortColumn) = 'loginusername' AND @sortorder = 'asc' THEN LoginUserName END  ) ASC ,      
    (CASE WHEN LOWER(@SortColumn) = 'loginusername'   AND @sortorder = 'desc' THEN LoginUserName END  ) DESC  ,       
    (CASE WHEN LOWER(@SortColumn) = 'loginstatus' AND @sortorder = 'asc' THEN LoginStatus   END  ) ASC ,      
    (CASE WHEN LOWER(@SortColumn) = 'loginstatus' AND @sortorder = 'desc'  THEN LoginStatus  END ) DESC  ,       
    (CASE WHEN LOWER(@SortColumn) = 'logintime' AND @sortorder = 'asc' THEN LoginTime  END ) ASC ,      
    (CASE WHEN LOWER(@SortColumn) = 'logintime' AND @sortorder = 'desc' THEN LoginTime  END ) DESC,  
    (CASE WHEN LOWER(@SortColumn) = 'logouttime' AND @sortorder = 'asc' THEN LogoutTime  END ) ASC ,      
    (CASE WHEN LOWER(@SortColumn) = 'logouttime' AND @sortorder = 'desc' THEN LogoutTime  END ) DESC, 
    (CASE WHEN LOWER(@SortColumn) = 'createdon' AND @sortorder = 'asc' THEN CreatedOn  END ) ASC ,      
    (CASE WHEN LOWER(@SortColumn) = 'createdon' AND @sortorder = 'desc' THEN CreatedOn  END ) DESC  
 
    OFFSET @PageSize * (@PageNumber - 1) ROWS    
    FETCH NEXT @PageSize ROWS ONLY    
    OPTION (RECOMPILE);    
END;