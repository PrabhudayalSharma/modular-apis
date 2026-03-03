--Use CatalystBehvOrganization 
--sp_helptext usp_GetClientDemographicInfo

--sp_helptext usp_admGetAllMaster

CREATE       procedure [dbo].[usp_admGetAllMaster]      
@type varchar(50)='',      
@OrganizationId int=0  ,    
@searchText varchar(50)=''     
as      
begin      
set nocount on;      
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;      
if ( PATINDEX('%DiagnosisStatus%', @type) >0 )      
select DiagnosisStatusId, DiagnosisStatusName, OrganizationId from prog.MasterDiagnosisStatus where isactive=1 and isdeleted=0;        
if ( PATINDEX('%IllnessAndSymptoms%', @type) >0 )        
select IllnessAndSymptomsId, IllnessType, OrganizationId, Symptoms from prog.MasterIllnessAndSymptoms where isactive=1 and isdeleted=0;        
if ( PATINDEX('%LabsTestType%', @type) >0 )       
select OrganizationId, TestTypeId, TestTypeName from prog.MasterLabsTestType where isactive=1 and isdeleted=0;        
if ( PATINDEX('%LateCancellationPlan%', @type) >0 )       
select OrganizationId, PlanId, PlanName from prog.MasterLateCancellationPlan where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Modality%', @type) >0 )        
select MasterModalityId, Name, OrganizationId from prog.MasterModality where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Psychotherapy%', @type) >0 )       
select MasterPsychotherapyId, Name, OrganizationId from prog.MasterPsychotherapy where isactive=1 and isdeleted=0;        
if ( PATINDEX('%TerminationReason%', @type) >0 )        
select OrganizationId, TerminationReasonId, TerminationReasonName from prog.MasterTerminationReason where isactive=1 and isdeleted=0;        
--if ( PATINDEX('%ActionPermission%', @type) >0 )        
--select ActionId, ActionName, DisplayOrder, ModuleId, OrganizationId, RoleId, ScreenId from mst.MasterActionPermission where isactive=1 and isdeleted=0;        
if ( PATINDEX('%AdjustmentGroupCode%', @type) >0 )        
select CodeDescription, GroupCode, MasterAdjustmentGroupCodeId, ReasonCode from mst.MasterAdjustmentGroupCode where isactive=1 and isdeleted=0;        
if ( PATINDEX('%AppointmentType%', @type) >0 )       
select AppointmentTypeId, AppointmentTypeName, OrganizationId from mst.MasterAppointmentType where isactive=1 and isdeleted=0;        
if ( PATINDEX('%CardType%', @type) >0 )       
select CardTypeId, CardTypeName, OrganizationId from mst.MasterCardType where isactive=1 and isdeleted=0;        
if (  PATINDEX('%|City|%', '|' + @type + '|') > 0)        
select CityId, CityName, MasterStateStateId, OrganizationId, StateID from mst.MasterCity where isactive=1 and isdeleted=0;        
if ( PATINDEX('%ClaimStatus%', @type) >0 )       
select MasterClaimStatusId, StatusName from mst.MasterClaimStatus where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Colors%', @type) >0 )       
select ColorCode, ColorId, OrganizationId from mst.MasterColors where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Countries%', @type) >0 )       
select CountryID, CountryName, OrganizationId from mst.MasterCountries where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Degree%', @type) >0 )       
select DegreeName, MasterDegreeId, OrganizationId from mst.MasterDegree where isactive=1 and isdeleted=0;        
if ( PATINDEX('%DiagnosisCode%', @type) >0 )      
select DiagnosisCode, DiagnosisCodeId, OrganizationId from mst.MasterDiagnosisCode where isactive=1 and isdeleted=0;        
if ( PATINDEX('%DocumentType%', @type) >0 )       
select DocumentName, DocumentTypeID, OrganizationId from mst.MasterDocumentType where isactive=1 and isdeleted=0;        
if (  PATINDEX('%|Ethinicity|%', '|' + @type + '|') > 0)       
select EthinicityId, EthinicityName, OrganizationId from mst.MasterEthinicity where isactive=1 and isdeleted=0;        
if (PATINDEX('%|Gender|%', '|' + @type + '|') > 0 )        
select GenderId, GenderName, OrganizationId from mst.MasterGender where isactive=1 and isdeleted=0;        
if (PATINDEX('%|GenderExpression|%', '|' + @type + '|') > 0)       
select GenderExpressionId, GenderExpressionName, OrganizationId from mst.MasterGenderExpression where isactive=1 and isdeleted=0;        
if ( PATINDEX('%ICDCode%', @type) >0 )        
select ICDCode, ICDCodeDesc, ICDCodeId, OrganizationId from mst.MasterICDCode where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Language%', @type) >0 )       
select LanguageId, LanguageName, OrganizationId from mst.MasterLanguage where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Locations%', @type) >0 )      
select LocationID, LocationName, OrganizationId from mst.MasterLocations where isactive=1 and isdeleted=0;        
if ( PATINDEX('%MaritalStatus%', @type) >0 )        
select MaritalStatusId, MaritalStatusName, OrganizationId from mst.MasterMaritalStatus where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Modifiers%', @type) >0 )        
select ModifierId, ModifierName, OrganizationId from mst.MasterModifiers where isactive=1 and isdeleted=0;        
if ( PATINDEX('%ScreeningToolQuestions%', @type) >0 )       
select Question, ScreeningToolQuestionId, TypeId from org.MasterScreeningToolQuestions where isactive=1 and isdeleted=0;        
if ( PATINDEX('%ModuleType%', @type) >0 )        
select DisplayOrder, isMenu, ModuleIcon, ModuleId, ModuleName, NavigationLink, OrganizationId, RoleId from mst.MasterModuleType where isactive=1 and isdeleted=0;        
if ( PATINDEX('%PaymentTypes%', @type) >0 )       
select AssociatedEntity, [Description], [Key], MasterPaymentTypeId, OrganizationId, PaymentType from mst.MasterPaymentTypes where isactive=1 and isdeleted=0;        
if ( PATINDEX('%PayRollgroups%', @type) >0 )       
select OrganizationId, PayRollGroupID, PayRollGroupName from mst.MasterPayRollgroups where isactive=1 and isdeleted=0;        
if ( PATINDEX('%PlaceOfService%', @type) >0 )        
select OrganizationId, PlaceCode, PlaceOfServiceCode, PlaceOfServiceId, PlaceOfServiceName from mst.MasterPlaceOfService where isactive=1 and isdeleted=0;        
if ( PATINDEX('%PrescribeClinician%', @type) >0 )       
select OrganizationId, PrescribeClinicionID, PrescribeClinicionName from mst.MasterPrescribeClinician where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Pronouns%', @type) >0 )       
select OrganizationId, PronounsId, PronounsName from mst.MasterPronouns where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Race%', @type) >0 )        
select OrganizationId, RaceId, RaceName from mst.MasterRace where isactive=1 and isdeleted=0;        
if ( PATINDEX('%RecurringSchedule%', @type) >0 )       
select OrganizationId, RecurringScheduleId, RecurringScheduleName from mst.MasterRecurringSchedule where isactive=1 and isdeleted=0;        
if ( PATINDEX('%ReferalSource%', @type) >0 )       
select OrganizationId, ReferalSourceID, ReferalSourceName from mst.MasterReferalSource where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Relationship%', @type) >0 )      
select OrganizationId, RelationshipID, RelationshipName, RelationshipType from mst.MasterRelationship where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Roles%', @type) >0 )       
select OrganizationId, RoleId, RoleName, TypeId from mst.MasterRoles where isactive=1 and isdeleted=0;        
if ( PATINDEX('%ScreeningType%', @type) >0 )       
select id, OrganizationId, type_name from mst.MasterScreeningType where isactive=1 and isdeleted=0;        
--if ( PATINDEX('%ScreenPermission%', @type) >0 )        
--select DisplayOrder, ModuleId, NavigationLink, OrganizationId, RoleId, ScreenIcon, ScreenId, ScreenName from mst.MasterScreenPermission where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Services%', @type) >0 )       
select OrganizationId, ServiceId, ServiceName from mst.MasterServices where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Specialitys%', @type) >0 )       
select OrganizationId, SpecialityID, SpecialityName from mst.MasterSpecialitys where isactive=1 and isdeleted=0;        
if ( PATINDEX('%State%', @type) >0 )       
select CountryID, OrganizationId, StateId, StateName, StateShortName from mst.MasterState where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Suffix%', @type) >0 )      
select OrganizationId, SuffixId, SuffixName from mst.MasterSuffix where isactive=1 and isdeleted=0;        
if ( PATINDEX('%TimeZones%', @type) >0 )      
SELECT 
    TimeZoneId AS MasterTimeZoneId,
    ShortName AS MasterTimeZoneName,
    NULL AS OrganizationId,
    CONCAT(
        ShortName, 
        ' (UTC', 
        CASE 
            WHEN StandardTimeOffset < 0 THEN '-' 
            ELSE '+' 
        END,
        RIGHT('0' + CAST(FLOOR(ABS(StandardTimeOffset) / 60) AS VARCHAR), 2), -- Hours portion with leading zero
        ':', 
        RIGHT('0' + CAST(ABS(StandardTimeOffset) % 60 AS VARCHAR), 2), -- Minutes portion with leading zero
        ')'
    ) AS MasterTimeZoneInUTC
FROM 
    mst.MasterTimeZone
WHERE 
    isactive = 1 
    AND isdeleted = 0;   
if ( PATINDEX('%WeekDays%', @type) >0 )       
select MasterWeekDaysId, OrganizationId, WeekDayName from mst.MasterWeekDays where isactive=1 and isdeleted=0;        
if ( PATINDEX('%DiagnosisDisease%', @type) >0 )       
select DiagnosisDiseaseId, DiagnosisDiseaseName, OrganizationId from prog.MasterDiagnosisDisease where isactive=1 and isdeleted=0;        
if ( PATINDEX('%DiagnosisPlan%', @type) >0 )        
select DiagnosisPlanId, DiagnosisPlanName, OrganizationId from prog.MasterDiagnosisPlan where isactive=1 and isdeleted=0;        
if ( PATINDEX('%OrgRole%', @type) >0 )         
select RoleId,RoleName,CodeKey from org.Roles where isactive=1 and isdeleted=0;        
if ( PATINDEX('%Payer%', @type) >0 )         
select InsuranceCompanyId,Name,InsuranceType from clm.InsuranceCompanies where isactive=1 and isdeleted=0;      
if ( PATINDEX('%Procedure%', @type) >0 )         
select ProcedureAppointmentId,ProcedureId,CPTCode,Description,    
ServiceUnit,    
Fee,    
PlaceOfServiceId,    
DefaultApptDurationId,    
ColorAssignedId,modifier ,
AddOnCharge
from org.[Procedure] where isactive=1 and isdeleted=0 and ProcedureId+Description like '%'+ @searchText+'%'    
order by ProcedureId+Description asc    
;      
if ( PATINDEX('%FacilityLocation%', @type) >0 )         
select OrgFacilitySetupLocationsId,LocationName,OrgFacilitiesSetupId,OrganizationId--,StartTime,EndTime,      
--,format(Convert(datetime,StartTime,101),'hh:mm tt')  StartTime ,      
--format(Convert(datetime,EndTime,101) ,'hh:mm tt') EndTime      
,case when isdate(StartTime)=1 then     
format(Convert(datetime,StartTime,101),'hh:mm tt') else '07:00 AM' end  StartTime ,      
case when isdate(StartTime)=1 then  format(Convert(datetime,EndTime,101) ,'hh:mm tt')     
 else '11:59 PM' end     
EndTime ,TimeZone    
from org.OrgFacilitySetupLocations where isactive=1 and isdeleted=0      
and (OrganizationId=@OrganizationId or @OrganizationId=0) ;   
--H  
if ( PATINDEX('%Client%', @type) >0 )         
select   
ClientId,[dbo].[udf_DecryptText](guid,FirstName)as FirstName,[dbo].[udf_DecryptText](guid,LastName)as LastName,  
[dbo].[udf_DecryptText](guid,Mrn) as Mrn  
from pat.clientInfo where isactive=1 and isdeleted=0;   
  
end