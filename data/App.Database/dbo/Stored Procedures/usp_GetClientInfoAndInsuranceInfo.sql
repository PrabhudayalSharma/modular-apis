CREATE     PROCEDURE [dbo].[usp_GetClientInfoAndInsuranceInfo]  --   1,0,1
    @OrganisationId INT,    
    @ProviderId INT = NULL,    
    @Status NVARCHAR(50) = NULL,    
    @ClinicianId INT = NULL,    
    @InsuranceProvider NVARCHAR(100) = NULL,    
    @Phone NVARCHAR(50) = NULL,    
    @DOBStartDate DATE = NULL,    
    @PageNumber INT = 1,    
    @PageSize INT = 10,    
    @SortColumn NVARCHAR(50) = 'ClientId',    
    @SortOrder NVARCHAR(4) = 'DESC' ,    
 @SearchText NVARCHAR(250) = ''     
AS    
BEGIN    
    -- Start the main query    
    WITH ClientData AS (    
        SELECT     
            C.ClientId,    
            C.OrganizationId,    
            dbo.udf_DecryptText(C.Guid, C.DOB) AS DOB,    
            dbo.udf_DecryptText(C.GUID, C.Username) AS Username,    
            CASE     
                WHEN dbo.udf_DecryptText(C.GUID, C.PreferredName) IS NULL OR dbo.udf_DecryptText(C.GUID, C.PreferredName) = ''     
                THEN dbo.udf_DecryptText(C.GUID, C.FirstName) + ' ' + dbo.udf_DecryptText(C.GUID, C.LastName)    
                ELSE dbo.udf_DecryptText(C.GUID, C.PreferredName) + ' (' + dbo.udf_DecryptText(C.GUID, C.FirstName) + ') ' + dbo.udf_DecryptText(C.GUID, C.LastName)    
            END AS ClientName,    
            C.IsActive,    
            C.HasPortalAccess AS PortalAccess,    
            C.ImageUrl,    
            -- Fetching Therapist and Prescribing Clinician    
            (SELECT TOP 1 A.TherapistId    
             FROM pat.PracticeAssignment A    
             WHERE A.ClientId = C.ClientId And A.IsActive=1) AS OrgMemberId,    
            (SELECT TOP 1 A.PrescribingClinicianId    
             FROM pat.PracticeAssignment A    
             WHERE A.ClientId = C.ClientId And A.IsActive=1) AS PrescribingClinicianId,    
            -- Fetching Insurance Details    
            (SELECT TOP 1 dbo.udf_DecryptText(I.GUID, I.InsuranceIdNumber)    
             FROM pat.ClientInsuranceAndSubscriberInfo I    
             WHERE I.ClientId = C.ClientId AND I.IsActive = 1 AND I.IsDeleted = 0    
             ORDER BY I.CreatedOn DESC) AS InsuranceId,    
            (SELECT TOP 1 I.InsuranceCompanyId    
             FROM pat.ClientInsuranceAndSubscriberInfo I    
             WHERE I.ClientId = C.ClientId AND I.IsActive = 1 AND I.IsDeleted = 0    
             ORDER BY I.CreatedOn DESC) AS InsuranceCompanyId,    
            -- Fetching Phone Number    
            (SELECT TOP 1 dbo.udf_DecryptText(P.GUID, P.phone)    
              FROM pat.ClientContactInfo P    
             WHERE P.ClientId = C.ClientId And p.IsActive=1) AS Phone,    
    (SELECT TOP 1 P.Guid    
              FROM pat.ClientContactInfo P    
             WHERE P.ClientId = C.ClientId And p.IsActive=1) AS PhoneGuid,    
    (SELECT TOP 1 P.ClientContactInfoId    
              FROM pat.ClientContactInfo P    
             WHERE P.ClientId = C.ClientId And p.IsActive=1) AS ClientContactInfoId,    
    -- Fetching Clinician    
            (SELECT TOP 1 MI.FirstName + ' ' + MI.LastName    
             FROM pat.PracticeAssignment PA    
             JOIN org.ORGMemberInfo MI ON PA.TherapistId = MI.OrgMemberId    
             WHERE PA.ClientId = C.ClientId And PA.IsActive=1) AS Clinician,    
            C.CreatedOn,    
   --Insurance Provider    
    (SELECT TOP 1 IC.Name FROM clm.InsuranceCompanies IC     
    Join  pat.ClientInsuranceAndSubscriberInfo I on     
    I.InsuranceCompanyId = IC.InsuranceCompanyId And IC.IsActive=1) AS InsuranceProvider        
        FROM pat.clientInfo C    
        WHERE C.OrganizationId = @OrganisationId    
          AND C.IsDeleted = 0    
    )    
    -- Applying filters dynamically    
    SELECT * FROM (    
        SELECT *,COUNT(CASE WHEN isactive = 1 THEN 1 END) OVER ()  AS totalrecords    
            --,(SELECT TOP 1 IC.Name FROM clm.InsuranceCompanies IC WHERE IC.InsuranceCompanyId = InsuranceCompanyId) AS InsuranceProvider    
        FROM ClientData    
        WHERE     
      1=1                
            -- Filter by Status    
 AND (@Status IS NULL OR @Status = 'All' OR     
                (@Status = 'Active' AND IsActive = 1) OR (@Status = 'Inactive' AND IsActive = 0))    
-- Filter by Clinician    
            AND (@ClinicianId IS NULL OR @ClinicianId = 0 OR OrgMemberId = @ClinicianId)    
            -- Filter by InsuranceProvider    
            AND (@InsuranceProvider IS NULL OR @InsuranceProvider='' OR InsuranceProvider = @InsuranceProvider)    
            -- Filter by Phone number    
            AND (@Phone IS NULL OR @Phone ='' OR LEFT(Phone, 2) = LEFT(@Phone, 2))    
            -- Filter by DOBStartDate    
            AND (@DOBStartDate IS NULL  OR CONVERT(DATE, DOB) = @DOBStartDate)    
    ) AS FilteredData    
        
 where     
 --isnull(FilteredData.IsDeleted,0)=0               
 --       AND     
  (( ISNULL(@searchText, '') <> '' and              
          (              
          FilteredData.ClientName LIKE '%' + @searchText + '%'                               
          )              
         )               
         OR ISNULL(@searchText, '') = '')      
     
 -- Apply Sorting    
     ORDER BY (CASE WHEN @sortcolumn = 'ClientName' AND @sortorder = 'asc' THEN FilteredData.ClientName  END  ) ASC ,              
        (CASE WHEN @sortcolumn = 'ClientName'   AND @sortorder = 'desc' THEN FilteredData.ClientName  END  ) DESC  ,               
        (CASE WHEN @sortcolumn = 'dob' AND @sortorder = 'asc' THEN FilteredData.dob  END  ) ASC ,              
        (CASE WHEN @sortcolumn = 'dob' AND @sortorder = 'desc'  THEN FilteredData.dob  END ) DESC  ,               
        (CASE WHEN @sortcolumn = 'clinician' AND @sortorder = 'asc' THEN FilteredData.clinician  END ) ASC ,              
        (CASE WHEN @sortcolumn = 'clinician' AND @sortorder = 'desc' THEN FilteredData.clinician  END ) DESC,              
        (CASE WHEN @sortcolumn = 'insuranceProvider' AND @sortorder = 'asc'  THEN FilteredData.insuranceProvider  END ) ASC ,           
  (CASE WHEN @sortcolumn = 'insuranceProvider'  AND @sortorder = 'desc'  THEN FilteredData.insuranceProvider  END ) DESC  ,    
  (CASE WHEN @sortcolumn = 'ClientId'  THEN FilteredData.ClientId  END ) DESC      
        offset @pagesize * (@pagenumber - 1) ROWS              
        FETCH NEXT @pagesize ROWS ONLY;        
    
END