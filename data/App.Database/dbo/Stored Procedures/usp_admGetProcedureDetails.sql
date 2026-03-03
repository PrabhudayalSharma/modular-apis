    
    
CREATE      Procedure [dbo].[usp_admGetProcedureDetails]  -- 1,1,1000     
@OrganizationId INT,  
@pageNumber INT          
,@pageSize INT          
,@sortColumn VARCHAR(100) = 'CreatedOn'          
,@sortOrder VARCHAR(10) = 'desc'          
,@searchText VARCHAR(250) = ''     
  
as          
BEGIN      
select * from (          
select           
ProcedureAppointmentId,    
OrganizationId,    
ProcedureId,    
CPTCode,    
Description,    
ServiceUnit,    
Fee,    
PlaceOfServiceId,    
DefaultApptDurationId,    
ColorAssignedId,    
BillInsurance,    
AddOnCharge,    
AllowableVisit,    
PatientReminder,DefaultAsNextAppt,    
TelehealthService,    
LaboratoryService,    
Inactive,    
ProgressNoteTypeId,    
NewVisitSpecialist,    
NewVisitTherapist,    
Modifier,    
IsDeleted,    
isnull(LastModifiedOn,CreatedOn) LastModifiedOn,  
CreatedOn,
COUNT(CASE WHEN isactive = 1 THEN 1 END) OVER ()  AS total_record       
    
from org.[Procedure]   WHERE @OrganizationId = OrganizationId   
      
) org          
      
where isnull(org.IsDeleted,0)=0           
 AND (( ISNULL(@searchText, '') <> '' and          
   (          
    org.CPTCode LIKE '%' + @searchText + '%'    
 OR org.ProcedureId LIKE '%' + @searchText + '%'        
   OR org.Description LIKE '%' + @searchText + '%'     
   )          
  )           
  OR ISNULL(@searchText, '') = '')          
ORDER BY (CASE WHEN @sortcolumn = 'CPTCode' AND @sortorder = 'asc' THEN org.[CPTCode]  END  ) ASC ,          
(CASE WHEN @sortcolumn = 'CPTCode'   AND @sortorder = 'desc' THEN org.[CPTCode]  END  ) DESC  ,      
(CASE WHEN @sortcolumn = 'ProcedureId' AND @sortorder = 'asc' THEN org.[ProcedureId]  END  ) ASC ,          
(CASE WHEN @sortcolumn = 'ProcedureId'   AND @sortorder = 'desc' THEN org.[ProcedureId]  END  ) DESC  ,      
(CASE WHEN @sortcolumn = 'LastModifiedOn'  THEN org.[LastModifiedOn]  END ) DESC ,
(CASE WHEN @sortColumn = 'CreatedOn' OR @sortColumn IS NULL THEN org.[CreatedOn] END) DESC
offset @pagesize * (@pagenumber - 1) ROWS          
FETCH NEXT @pagesize ROWS ONLY;          
          
END