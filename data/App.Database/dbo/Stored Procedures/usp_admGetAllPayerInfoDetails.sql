CREATE   Procedure [dbo].[usp_admGetAllPayerInfoDetails] -- [dbo].[usp_admGetAllPayerInfoDetails]  1,1,1000       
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
InsuranceCompanyId,
Name,
OrganizationId,
InsuranceType,
Address,
City,
State,
Fax,
TaxId,
Zip,
Phone,
Email,
CarrierPayerID,
AcceptAssignment,
DisplayInPatientPortal,
CreatedBy,
IsActive,
isnull(LastModifiedOn,CreatedOn) LastModifiedOn,   
CreatedOn,
COUNT(CASE WHEN isactive = 1 OR isactive =0 THEN 1 END) OVER ()  AS total_record      
FROM clm.[InsuranceCompanies]
        WHERE OrganizationId = @OrganizationId
          AND ISNULL(IsDeleted, 0) = 0
          AND (
              ISNULL(@searchText, '') = ''
              OR (Name LIKE '%' + @searchText + '%' OR CAST(InsuranceCompanyId AS VARCHAR) LIKE '%' + @searchText + '%')
          )
    ) AS org
   ORDER BY
		   (CASE WHEN @sortcolumn = 'Name' AND @sortorder = 'asc' THEN org.[Name]  END  ) ASC ,   
		   (CASE WHEN @sortcolumn = 'Name' AND @sortorder = 'desc' THEN org.[Name]  END  ) DESC ,
		   (CASE WHEN @sortcolumn = 'Email' AND @sortorder = 'asc' THEN org.[Email]  END  ) ASC ,
		   (CASE WHEN @sortcolumn = 'Email' AND @sortorder = 'desc' THEN org.[Name]  END  ) DESC ,
           (CASE WHEN @sortcolumn = 'LastModifiedOn'  THEN org.[LastModifiedOn]  END ) DESC ,  
           (CASE WHEN @sortColumn = 'CreatedOn' OR @sortColumn IS NULL THEN org.[CreatedOn] END) DESC  
    OFFSET @pageSize * (@pageNumber - 1) ROWS
    FETCH NEXT @pageSize ROWS ONLY;
END