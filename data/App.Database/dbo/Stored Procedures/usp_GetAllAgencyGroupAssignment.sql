--Use CatalystBehvOrganization 
--sp_helptext usp_GetClientInfoAndInsuranceInfo

--Select * from [Org].[OrgFacilitySetupLocations] 
--Select * from [Org].[OrgGroupAssignment] 
--Select * from Org.OrgPatientGroupEnrollment  
--Select * from [Org].[OrgMemberInfo]

CREATE    PROCEDURE [usp_GetAllAgencyGroupAssignment]   
  @OrganizationId INT  
 ,@GroupName VARCHAR(200)=null  
 ,@GroupId VARCHAR(50)=null  
 ,@ProviderId INT  
 ,@LocationId INT  
 ,@IsActive bit =null  
 ,@PageNumber INT = 1      
    ,@PageSize INT = 10      
    ,@SortColumn NVARCHAR(50) = 'groupassignmentid'     
    ,@SortOrder NVARCHAR(4) = 'DESC'       
AS  
BEGIN  
SELECT * FROM   
(    
SELECT AGA.GroupAssignmentId  
  ,AGA.GroupId  
  ,AGA.GroupName  
  ,AGA.MIN  
  ,AGA.MAX  
  ,AGA.ApptDuration  
  ,AGA.IsActive  
  ,AGA.IsDeleted  
  ,ISNULL(member.FirstName + ' ' + member.LastName, '') AS PrimaryProvider  
  ,loc.LocationName as LocationName  
     ,(select count(Enroll.ClientId) from Org.OrgPatientGroupEnrollment Enroll   
   where Enroll.GroupAssignmentId=AGA.GroupAssignmentId   
     and Enroll.IsDeleted=0 and Enroll.IsActive=1 ) as Enrollment  
  ,(SELECT COUNT(*) FROM [Org].[OrgGroupAssignment] WHERE AGA.IsActive=1 AND AGA.IsDeleted = 0) AS totalrecords       
  FROM [Org].[OrgGroupAssignment] AGA  
      LEFT JOIN [Org].[OrgMemberInfo] member ON AGA.PrimaryProviderId = member.OrgMemberId  
   left Join [Org].[OrgFacilitySetupLocations] loc on AGA.LocationId=loc.OrgFacilitySetupLocationsId  
  
   WHERE AGA.OrganizationId = @OrganizationId  
  AND (@IsActive IS NULL OR (AGA.IsActive=@IsActive))  
  AND (  
   ISNull(@ProviderId, 0) = 0  
   OR AGA.PrimaryProviderId = @ProviderId  
   )  
  AND(  
   ISNULL(@LocationId,0) = 0  
   OR AGA.LocationId=@LocationId  
   )  
  AND(  
   ISNULL(@GroupId,'0')='0'  
   OR AGA.GroupId LIKE '%'+@GroupId+'%'  
   )  
  AND(  
   ISNULL(@GroupName,'0')='0'  
   OR AGA.GroupName LIKE '%'+@GroupName+'%'  
   )  
  AND AGA.IsDeleted=0  
) ORG  
  
ORDER BY (CASE WHEN LOWER(@sortcolumn) = 'groupid' AND Lower(@sortorder) = 'asc' THEN org.groupid  END  ) ASC ,          
        (CASE WHEN LOWER(@sortcolumn) = 'groupid'   AND Lower(@sortorder) = 'desc' THEN org.groupid  END  ) DESC  ,           
        (CASE WHEN LOWER(@sortcolumn) = 'groupname' AND Lower(@sortorder) = 'asc' THEN org.groupname  END  ) ASC ,          
        (CASE WHEN LOWER(@sortcolumn) = 'groupname' AND Lower(@sortorder) = 'desc'  THEN org.groupname  END ) DESC  ,                   
  (CASE WHEN LOWER(@sortcolumn) = 'enrollment' AND Lower(@sortorder) = 'asc' THEN org.Enrollment  END ) ASC ,          
        (CASE WHEN LOWER(@sortcolumn) = 'enrollment' AND Lower(@sortorder) = 'desc' THEN org.Enrollment END ) DESC,   
  (CASE WHEN LOWER(@sortcolumn) = 'min' AND Lower(@sortorder) = 'asc' THEN org.Min  END ) ASC ,          
        (CASE WHEN LOWER(@sortcolumn) = 'min' AND Lower(@sortorder) = 'desc' THEN org.Min END ) DESC,   
  (CASE WHEN LOWER(@sortcolumn) = 'max' AND Lower(@sortorder) = 'asc' THEN org.Max END ) ASC ,          
        (CASE WHEN LOWER(@sortcolumn) = 'max' AND Lower(@sortorder) = 'desc' THEN org.Max END ) DESC,   
  (CASE WHEN LOWER(@sortcolumn) = 'location' AND Lower(@sortorder) = 'asc' THEN org.LocationName  END ) ASC ,          
        (CASE WHEN LOWER(@sortcolumn) = 'location' AND Lower(@sortorder) = 'desc' THEN org.LocationName END ) DESC,    
  (CASE WHEN LOWER(@sortcolumn) = 'primaryprovider' AND Lower(@sortorder) = 'asc' THEN org.primaryprovider  END ) ASC ,          
        (CASE WHEN LOWER(@sortcolumn) = 'primaryprovider' AND Lower(@sortorder) = 'desc' THEN org.primaryprovider END ) DESC,              
        (CASE WHEN LOWER(@sortcolumn) = 'groupassignmentid'  THEN org.GroupAssignmentId  END ) DESC          
        offset @pagesize * (@pagenumber - 1) ROWS          
        FETCH NEXT @pagesize ROWS ONLY;       
  
END