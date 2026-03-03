-- =============================================    
-- Author:  Girish Sahare    
-- Create date: 23 Aug 2024   
-- Description: Get the Staff list
-- =============================================   
CREATE      procedure [dbo].[usp_admGetMemberList]  
 @PageNumber INT  =1
,@PageSize INT  =10
,@sortColumn VARCHAR(100) = ''  
,@sortOrder VARCHAR(10) = ''  
,@searchText VARCHAR(250) = ''  
,@IsClinical bit=1
,@staffRoleId int=0
,@OrganizationId int=1
,@IsActive smallint =-1
as  
begin 
Set Nocount On
select     
	staff.OrgMemberId,staff.OrganizationId,
	staff.HasPortalAccess,staff.ImageUrl,staff.DateOfBirth,
	staff.FirstName,staff.LastName,staff.IsClinicalMember,
	contact.PhoneNumber,contact.Role, staff.IsActive,
	staff.Username,contact.DateOfHire, staff.HasOrgAccess,
	Roles.RoleName,
	staff.userid,
	COUNT(staff.OrgMemberId) OVER ()  AS totalrecords
from org.OrgMemberInfo staff 
left join org.OrgMemberContactInfo contact
on staff.OrgMemberId=contact.OrgMemberId  
left join mst.MasterRoles Roles on Roles.RoleId=contact.Role
where staff.OrganizationId=@OrganizationId and staff.isdeleted=0 --and staff.isactive=1
and  staff.IsClinicalMember=@isClinical 
and (staff.IsActive =@IsActive or @IsActive =-1)
 and (( ISNULL(@StaffRoleId, 0) <> 0 and  
   (  
   contact.Role =@StaffRoleId
 
   
   )  
  )   
  OR ISNULL(@StaffRoleId, 0) = 0) 
 and (( ISNULL(@searchText, '') <> '' and  
   (  
   staff.FirstName LIKE '%' + @searchText + '%'  
   OR staff.LastName LIKE '%' + @searchText + '%'  
   
   )  
  )   
  OR ISNULL(@searchText, '') = '') 
  ORDER BY (CASE WHEN @sortcolumn = 'name' AND @sortorder = 'asc' THEN staff.FirstName  END  ) ASC ,  
(CASE WHEN @sortcolumn = 'name'   AND @sortorder = 'desc' THEN staff.FirstName  END  ) DESC  ,   
(CASE WHEN @sortcolumn = 'DOB' AND @sortorder = 'asc' THEN staff.DateOfBirth  END  ) ASC ,  
(CASE WHEN @sortcolumn = 'DOB' AND @sortorder = 'desc'  THEN staff.DateOfBirth  END ) DESC  ,   
(CASE WHEN @sortcolumn = 'phoneNo' AND @sortorder = 'asc' THEN contact.PhoneNumber  END ) ASC ,  
(CASE WHEN @sortcolumn = 'phoneNo' AND @sortorder = 'desc' THEN contact.PhoneNumber  END ) DESC,  
(CASE WHEN @sortcolumn = 'roleName' AND @sortorder = 'asc' THEN Roles.RoleName  END ) ASC ,  
(CASE WHEN @sortcolumn = 'roleName' AND @sortorder = 'desc' THEN Roles.RoleName  END ) DESC, 
(CASE WHEN @sortcolumn = 'isActive' AND @sortorder = 'asc' THEN staff.isActive  END ) ASC ,  
(CASE WHEN @sortcolumn = 'isActive' AND @sortorder = 'desc' THEN staff.isActive  END ) DESC,
(CASE WHEN @sortcolumn = 'HasPortalAccess' AND @sortorder = 'asc' THEN staff.HasPortalAccess  END ) ASC ,  
(CASE WHEN @sortcolumn = 'HasPortalAccess' AND @sortorder = 'desc' THEN staff.HasPortalAccess  END ) DESC,
(CASE WHEN @sortcolumn = 'hasOrgAccess' AND @sortorder = 'asc' THEN staff.hasOrgAccess  END ) ASC ,  
(CASE WHEN @sortcolumn = 'hasOrgAccess' AND @sortorder = 'desc' THEN staff.hasOrgAccess  END ) DESC,
(CASE WHEN @sortcolumn = ''  THEN staff.OrgMemberId  END ) DESC  
offset @pagesize * (@pagenumber - 1) ROWS  
FETCH NEXT @pagesize ROWS ONLY;  

end