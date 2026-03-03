

CREATE    PROCEDURE [dbo].[usp_GetAllOrgGroupAttendace]     
  @GroupAssesmentId INT    
 ,@PageNumber INT = 1        
 ,@PageSize INT = 10 
 ,@SearchText NVARCHAR(100) =''
 ,@SortColumn NVARCHAR(50) = 'groupattendancesettingId'       
 ,@SortOrder NVARCHAR(4) = 'DESC'         
AS    
BEGIN    
SELECT * FROM     
(      
SELECT   
    GroupAttendanceSettingId,
    GroupAssessmentId,
    Label,
    SystemStatus,
    PrimaryCode,
    CPTCode,
    Charge,
    Unit,
    ServiceUnit,
    Modifier,
    AddOnCode,
    AddOnCPTCode,
    AddOnCharge,
    AddOnUnit,
    AddOnServiceUnit,
    AddOnModifier,
    NoteTemplate,
	IsActive ,IsDeleted,
  COUNT(CASE WHEN isactive = 1 THEN 1 END) OVER ()  AS  TotalRecords  
  from org.OrgGroupAttendanceSetting     
  Where GroupAssessmentId=@GroupAssesmentId 
) org
where isnull(org.IsDeleted,0)=0           
        AND (( ISNULL(@searchText, '') <> '' and          
          (          
          org.label LIKE '%' + @searchText + '%'          
          OR org.systemstatus LIKE '%' + @searchText + '%'          
          OR org.notetemplate LIKE '%' + @searchText + '%'          
          )          
         )           
         OR ISNULL(@searchText, '') = '')     
    
ORDER BY (CASE WHEN LOWER(@sortcolumn) = 'label' AND Lower(@sortorder) = 'asc' THEN org.Label  END  ) ASC ,            
        (CASE WHEN LOWER(@sortcolumn) = 'label'   AND Lower(@sortorder) = 'desc' THEN org.Label  END  ) DESC  ,             
        (CASE WHEN LOWER(@sortcolumn) = 'systemstatus' AND Lower(@sortorder) = 'asc' THEN org.SystemStatus  END  ) ASC ,            
        (CASE WHEN LOWER(@sortcolumn) = 'systemstatus' AND Lower(@sortorder) = 'desc'  THEN org.SystemStatus  END ) DESC  ,                     
        (CASE WHEN LOWER(@sortcolumn) = 'primarycode' AND Lower(@sortorder) = 'asc' THEN org.PrimaryCode  END ) ASC ,            
        (CASE WHEN LOWER(@sortcolumn) = 'primarycode' AND Lower(@sortorder) = 'desc' THEN org.PrimaryCode END ) DESC,  
		(CASE WHEN LOWER(@sortcolumn) = 'fee' AND Lower(@sortorder) = 'asc' THEN org.Charge  END ) ASC ,            
        (CASE WHEN LOWER(@sortcolumn) = 'fee' AND Lower(@sortorder) = 'desc' THEN org.Charge END ) DESC,  
		(CASE WHEN LOWER(@sortcolumn) = 'notetemplate' AND Lower(@sortorder) = 'asc' THEN org.NoteTemplate  END ) ASC ,            
        (CASE WHEN LOWER(@sortcolumn) = 'notetemplate' AND Lower(@sortorder) = 'desc' THEN org.NoteTemplate END ) DESC,  
        (CASE WHEN LOWER(@sortcolumn) = 'groupattendancesettingId'  THEN org.GroupAttendanceSettingId  END ) DESC            
        offset @pagesize * (@pagenumber - 1) ROWS            
        FETCH NEXT @pagesize ROWS ONLY;         
    
END