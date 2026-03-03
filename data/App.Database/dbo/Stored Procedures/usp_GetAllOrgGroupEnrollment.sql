
  
CREATE   PROCEDURE [dbo].[usp_GetAllOrgGroupEnrollment]   
  @GroupId VARCHAR(50)=null  
 ,@PageNumber INT = 1      
 ,@PageSize INT = 10      
 ,@SortColumn NVARCHAR(50) = 'patientgroupenrollmentId'     
 ,@SortOrder NVARCHAR(4) = 'DESC' 
 ,@type int=3
AS  
BEGIN  
declare @timezone varchar(10),@currentdate datetime2=getutcdate()

select @timezone =timezone from org.OrgGroupAssignment g inner join org.OrgFacilitySetupLocations l
on g.locationid=l.OrgFacilitySetupLocationsId;

set @timezone=isnull(@timezone,'pst')

SELECT * FROM   
(    
SELECT 
  PE.PatientGroupEnrollmentId,  
  c.ClientId AS ClientId,
  [dbo].[udf_DecryptText](c.guid,c.FirstName) + ' ' + [dbo].[udf_DecryptText](c.guid,c.LastName) AS PatientName,
  [dbo].[udf_DecryptText](c.guid,c.MRN) AS MRN,
  PE.StartDate,
  PE.EndDate,
  COUNT(CASE WHEN PE.isactive = 1 THEN 1 END) OVER ()  AS  TotalRecords
  from Org.OrgPatientGroupEnrollment PE
  INNER JOIN 
  pat.ClientInfo c ON PE.ClientId = c.ClientId
  WHERE  
        PE.GroupAssignmentId = @GroupId And PE.IsDeleted=0  
		and 
		((@type=0  and PE.EndDate is not null
		and dbo.udf_GetUtcDateTimeByTimezone(PE.EndDate, isnull(@timezone,'pst')) <=@currentdate) or @type<>0 )
		and
		((@type=2      and PE.StartDate is not null
		and dbo.udf_GetUtcDateTimeByTimezone(PE.StartDate, isnull(@timezone,'pst')) >@currentdate
		) or @type<>2 )	
        and
		((@type=1 
		 and isnull(dbo.udf_GetUtcDateTimeByTimezone(PE.StartDate, isnull(@timezone,'pst')),@currentdate) <= @currentdate	
		  and isnull(dbo.udf_GetUtcDateTimeByTimezone(PE.enddate, isnull(@timezone,'pst')),Dateadd(dd,1,@currentdate)) >= @currentdate	
		) or @type<>1 )

) org  
  
ORDER BY (CASE WHEN LOWER(@sortcolumn) = 'patientname' AND Lower(@sortorder) = 'asc' THEN org.patientname  END  ) ASC ,          
        (CASE WHEN LOWER(@sortcolumn) = 'patientname'   AND Lower(@sortorder) = 'desc' THEN org.patientname  END  ) DESC  ,           
        (CASE WHEN LOWER(@sortcolumn) = 'startDate' AND Lower(@sortorder) = 'asc' THEN org.StartDate  END  ) ASC ,          
        (CASE WHEN LOWER(@sortcolumn) = 'startDate' AND Lower(@sortorder) = 'desc'  THEN org.StartDate  END ) DESC  ,                   
        (CASE WHEN LOWER(@sortcolumn) = 'endDate' AND Lower(@sortorder) = 'asc' THEN org.EndDate  END ) ASC ,          
        (CASE WHEN LOWER(@sortcolumn) = 'endDate' AND Lower(@sortorder) = 'desc' THEN org.EndDate END ) DESC,   
        (CASE WHEN LOWER(@sortcolumn) = 'patientgroupenrollmentId'  THEN org.PatientGroupEnrollmentId  END ) DESC          
        offset @pagesize * (@pagenumber - 1) ROWS          
        FETCH NEXT @pagesize ROWS ONLY;       
  
END