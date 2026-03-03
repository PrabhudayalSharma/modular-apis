
 
CREATE    PROCEDURE [usp_GetAllGroupApptEnroll_Attendees]     
  @GroupAssignmentId INT
 ,@StartDate [datetime2](7)
 ,@EndDate  [datetime2](7)
 ,@AppointmentId INT
 ,@PageNumber INT = 1        
 ,@PageSize INT = 10 
 ,@SearchText NVARCHAR(100) 
 ,@SortColumn NVARCHAR(50) = 'patientgroupenrollmentid'       
 ,@SortOrder NVARCHAR(4) = 'DESC'         
AS    
BEGIN    
SELECT * FROM     
(      
SELECT 
    @AppointmentId As AppointmentId,
	RT.GroupAssignmentId,
    RT.PatientGroupEnrollmentId,
    @StartDate As StartDate ,
    @EndDate As EndDate,    
	RT.IsActive ,
	RT.IsDeleted,
	RT.ClientId,
	CONCAT([dbo].[udf_DecryptText](CI.guid,CI.FirstName) ,[dbo].[udf_DecryptText](CI.guid,CI.LastName))As PatientName,
    COUNT(CASE WHEN RT.isactive = 1 THEN 1 END) OVER ()  AS  TotalRecords  
  from org.OrgPatientGroupEnrollment RT 
  left Join pat.ClientInfo CI
  on CI.ClientId=RT.ClientId
  Where  GroupAssignmentId=@GroupAssignmentId and RT.IsActive=1 and RT.IsDeleted=0
) org
where isnull(org.IsDeleted,0)=0           
        AND (( ISNULL(@searchText, '') <> '' and          
          (          
          org.PatientName LIKE '%' + @searchText + '%'                             
          )          
         )           
         OR ISNULL(@searchText, '') = '')     
    
ORDER BY (CASE WHEN LOWER(@sortcolumn) = 'patientname' AND Lower(@sortorder) = 'asc' THEN org.patientname  END  ) ASC ,            
        (CASE WHEN LOWER(@sortcolumn) = 'patientname'   AND Lower(@sortorder) = 'desc' THEN org.patientname  END  ) DESC  ,             
        (CASE WHEN LOWER(@sortcolumn) = 'startdate' AND Lower(@sortorder) = 'asc' THEN org.startdate  END  ) ASC ,            
        (CASE WHEN LOWER(@sortcolumn) = 'startdate' AND Lower(@sortorder) = 'desc'  THEN org.startdate  END ) DESC  ,                     
        (CASE WHEN LOWER(@sortcolumn) = 'enddate' AND Lower(@sortorder) = 'asc' THEN org.enddate  END ) ASC ,            
        (CASE WHEN LOWER(@sortcolumn) = 'enddate' AND Lower(@sortorder) = 'desc' THEN org.enddate END ) DESC,  		
        (CASE WHEN LOWER(@sortcolumn) = 'patientgroupenrollmentid'  THEN org.PatientGroupEnrollmentId  END ) DESC            
        offset @pagesize * (@pagenumber - 1) ROWS            
        FETCH NEXT @pagesize ROWS ONLY;             
END