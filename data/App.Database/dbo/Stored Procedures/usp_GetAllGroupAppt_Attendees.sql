CREATE    PROCEDURE [dbo].[usp_GetAllGroupAppt_Attendees]     
  @GroupAssignmentId INT
 ,@AppointmentId INT
 ,@PageNumber INT = 1        
 ,@PageSize INT = 10 
 ,@SearchText NVARCHAR(100) =''
 ,@SortColumn NVARCHAR(50) = 'grouprecordattendanceid'       
 ,@SortOrder NVARCHAR(4) = 'DESC'         
AS    
BEGIN    
declare @timezone varchar(10),@startdate datetime2,@starttime datetime2
select top 1 @timezone =timezone,@startdate=startdate,@starttime=apt.starttime from org.OrgFacilitySetupLocations l inner join pat.ClientAppointments  apt
on l.OrgFacilitySetupLocationsId=apt.Locationid
where apt.AppointmentId=@AppointmentId

set @timezone=isnull(@timezone,'pst')


SELECT * FROM  (
SELECT distinct
    apt.AppointmentId,
	apt.GroupId GroupAssignmentId,
	RT.GroupRecordAttendanceId,
    RT.AttendanceStatusId,
 dbo.udf_DateTimeWithTimezone( apt.StartTime,@timezone )  StartDate,
 dbo.udf_DateTimeWithTimezone(apt.EndTime ,@timezone )   Enddate,    
	isnull(RT.IsActive,apt.isactive) isactive ,
	isnull(RT.IsDeleted,apt.IsDeleted) IsDeleted,
	apt.ClientId,
	CI.FirstName +space(1)+CI.LastName As PatientName,
    COUNT(CASE WHEN RT.isactive = 1 THEN 1 END) OVER ()  AS  TotalRecords     
from
  pat.ClientAppointments apt left join
  org.OrgGroupRecordAttendance RT 
 on apt.AppointmentId=rt.AppointmentId and apt.startdate=@startdate and apt.starttime=@starttime 
 and   apt.GroupId=@GroupAssignmentId 
 left join VW_ClientInfo ci   on 
 apt.ClientId=ci.ClientId and ci.OrganizationId=apt.OrganizationId
  Where  apt.GroupId=@GroupAssignmentId  and apt.startdate=@startdate and apt.starttime=@starttime 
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
        (CASE WHEN LOWER(@sortcolumn) = 'enddate' AND Lower(@sortorder) = 'asc' THEN org.Enddate  END ) ASC ,            
        (CASE WHEN LOWER(@sortcolumn) = 'enddate' AND Lower(@sortorder) = 'desc' THEN org.Enddate END ) DESC,  		
        (CASE WHEN LOWER(@sortcolumn) = 'grouprecordattendanceid'  THEN org.GroupRecordAttendanceId  END ) DESC            
        offset @pagesize * (@pagenumber - 1) ROWS            
        FETCH NEXT @pagesize ROWS ONLY; 



		--truncate table org.OrgGroupRecordAttendance
--SELECT * FROM     
--(      
--SELECT 
--    RT.AppointmentId,
--	RT.GroupAssignmentId,
--	RT.GroupRecordAttendanceId,
--    RT.AttendanceStatusId,
-- dbo.udf_DateTimeWithTimezone( apt.StartTime,@timezone )  StartDate,
-- dbo.udf_DateTimeWithTimezone(apt.EndTime ,@timezone )   Enddate,    
--	RT.IsActive ,
--	RT.IsDeleted,
--	RT.ClientId,
--	CONCAT([dbo].[udf_DecryptText](CI.guid,CI.FirstName) ,[dbo].[udf_DecryptText](CI.guid,CI.LastName))As PatientName,
--    COUNT(CASE WHEN RT.isactive = 1 THEN 1 END) OVER ()  AS  TotalRecords  
--  from
--  pat.ClientAppointments apt left join
--  org.OrgGroupRecordAttendance RT 
-- on apt.AppointmentId=rt.AppointmentId
--  left Join pat.ClientInfo CI
--  on CI.ClientId=RT.ClientId
--  Where apt.AppointmentId=@AppointmentId AND GroupAssignmentId=@GroupAssignmentId
--) org
--where isnull(org.IsDeleted,0)=0           
--        AND (( ISNULL(@searchText, '') <> '' and          
--          (          
--          org.PatientName LIKE '%' + @searchText + '%'                             
--          )          
--         )           
--         OR ISNULL(@searchText, '') = '')     
    
--ORDER BY (CASE WHEN LOWER(@sortcolumn) = 'patientname' AND Lower(@sortorder) = 'asc' THEN org.patientname  END  ) ASC ,            
--        (CASE WHEN LOWER(@sortcolumn) = 'patientname'   AND Lower(@sortorder) = 'desc' THEN org.patientname  END  ) DESC  ,             
--        (CASE WHEN LOWER(@sortcolumn) = 'startdate' AND Lower(@sortorder) = 'asc' THEN org.startdate  END  ) ASC ,            
--        (CASE WHEN LOWER(@sortcolumn) = 'startdate' AND Lower(@sortorder) = 'desc'  THEN org.startdate  END ) DESC  ,                     
--        (CASE WHEN LOWER(@sortcolumn) = 'enddate' AND Lower(@sortorder) = 'asc' THEN org.Enddate  END ) ASC ,            
--        (CASE WHEN LOWER(@sortcolumn) = 'enddate' AND Lower(@sortorder) = 'desc' THEN org.Enddate END ) DESC,  		
--        (CASE WHEN LOWER(@sortcolumn) = 'grouprecordattendanceid'  THEN org.GroupRecordAttendanceId  END ) DESC            
--        offset @pagesize * (@pagenumber - 1) ROWS            
--        FETCH NEXT @pagesize ROWS ONLY;             
END