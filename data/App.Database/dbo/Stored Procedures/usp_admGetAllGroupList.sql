create   procedure dbo.usp_admGetAllGroupList
  @OrganizationId INT,
  @isAll bit =0
as
begin
Set Nocount On
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

select  ga.GroupAssignmentId ,
 GroupId ,
 GroupName ,
 PrimaryProviderId ,
 SeconderyProviderId ,
 CPTCode ,
 ApptDuration ,
 LocationId  from org.OrgGroupAssignment ga
left join (
select GroupAssignmentId,count(ClientId) cnt from org.OrgPatientGroupEnrollment where isactive=1 and isdeleted=0
group by GroupAssignmentId) gp
on ga.GroupAssignmentId=gp.GroupAssignmentId and ga.OrganizationId=@OrganizationId
where ((@isAll=0 and  gp.GroupAssignmentId is not null) or @isAll=1) and ga.OrganizationId=@OrganizationId
order by ga.GroupName

end