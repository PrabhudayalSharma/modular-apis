CREATE PROCEDURE [dbo].[usp_clmGetClaimDetails]
    @OrganizationId INT,
    @PageSize INT = 1000,
    @PageNumber INT = 0,
    @InsuranceCompanyId INT = NULL,
    @ProviderId INT = NULL,
    @PatientId INT = NULL,
    @StartDate DATETIME = NULL,
    @IsPaid INT = NULL,
    @SortColumn NVARCHAR(100) = 'claimid',
    @SortDirection NVARCHAR(4) = 'DESC'
AS
BEGIN
    SET NOCOUNT ON;

    -- Declare a variable to store the total count
    DECLARE @TotalCount INT;
    DECLARE @TotalAmount DECIMAL(18, 2);

    -- Calculate the total count
    SELECT @TotalCount = COUNT(*)
    FROM [clm].[Claims] CLM
    WHERE CLM.[OrganizationId] = @OrganizationId
          AND (
                  @InsuranceCompanyId IS NULL
                  OR CLM.[PatientInsuranceId] = @InsuranceCompanyId
              )
          AND (
                  @StartDate IS NULL
                  OR CLM.[SubmittedDate] >= @StartDate
              );

    -- Calculate the total amount



    -- Retrieve paginated results with filtering
    SELECT CLM.[ClaimId],
           CLM.[DOS],
           CLM.[ClaimStatus],
           CLM.[AdditionalClaimInfo],
           CLM.[SubmissionType],
           CLM.[SubmittedDate],
           CLM.[ClaimPaymentStatus],
           CLM.[ClaimSettledDate],
           CLM.AppointmentId,
           IC.[Name] AS InsuranceCompanyName,
           [dbo].[udf_DecryptText](ACI.[Guid], ACI.FirstName) AS Pat_Name_f,
           [dbo].[udf_DecryptText](ACI.[Guid], ACI.LastName) AS Pat_Name_l,
		   CAST([dbo].[udf_DecryptText](ACI.[Guid], ACI.[DOB]) AS DATE) [DOB],
           AMI.FirstName AS Prov_Name_f,
           AMI.LastName AS Prov_Name_l,
           ACI.ClientId AS PatientId,
           ACS.InsuranceID AS PatientInsuranceId,
           ACI.MRN AS MRN,
           (
               SELECT ISNULL(SUM(SL.TotalAmount), 0)
               FROM [clm].[ClaimServiceLine] SL
               WHERE SL.[ClaimId] = CLM.[ClaimId]
           ) AS TotalAmount,
           (
               SELECT STUFF(
                (
                    SELECT ',' + CSL.ServiceCode
                    FROM [clm].[ClaimServiceLine] CSL
                    WHERE CSL.[ClaimId] = CLM.[ClaimId]
                    FOR XML PATH('')
                ), 1, 1, '')
           ) AS CptCodes
    FROM [clm].[Claims] CLM
        JOIN [pat].[ClientAddressContactInfo] ACA
            ON CLM.[PatientAddressID] = ACA.[ClientAddressContactInfoId]
        JOIN [pat].[ClientInfo] ACI
            ON CLM.[PatientId] = ACI.[ClientId]
        JOIN [pat].[ClientInsuranceAndSubscriberInfo] ACS
            ON ACI.[ClientId] = ACS.ClientId
        JOIN [org].[OrgMemberInfo] AMI
            ON CLM.[ProviderId] = AMI.[OrgMemberId]
        JOIN [pat].[ClientInsuranceAndSubscriberInfo] AINS
            ON AINS.ClientInsuranceAndSubscriberInfoId = CLM.PatientInsuranceId
        JOIN [clm].[InsuranceCompanies] IC
            ON IC.InsuranceCompanyId = AINS.InsuranceCompanyId
    WHERE CLM.[OrganizationId] = @OrganizationId
          AND (
                  @InsuranceCompanyId IS NULL
                  OR AINS.InsuranceCompanyId = @InsuranceCompanyId
              )
          AND (
                  @ProviderId IS NULL
                  OR AMI.[OrgMemberId] = @ProviderId
              )
          AND (
                  @PatientId IS NULL
                  OR ACI.[ClientId] = @PatientId
              )
          AND (
                  @StartDate IS NULL
                  OR CLM.[SubmittedDate] >= @StartDate
              )
          AND (
                  CLM.ClaimStatus IS NULL
                  OR CLM.ClaimStatus = 1
              )
          AND (CLM.IsActive = 1)
          AND (CLM.IsDeleted = 0)
          AND (
                  @IsPaid IS NULL
                  OR CLM.ClaimPaymentStatus = @IsPaid
              )
          AND (ACS.InsuranceTypeId = 1)
    ORDER BY (CASE
                  WHEN LOWER(@SortColumn) = ''
                     AND LOWER(@SortDirection) = '' THEN
                      CLM.ClaimId
              END
             ) DESC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'claimid'
                       AND LOWER(@SortDirection) = 'asc' THEN
                      CLM.ClaimId
              END
             ) ASC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'claimid'
                       AND LOWER(@SortDirection) = 'desc' THEN
                      CLM.ClaimId
              END
             ) DESC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'dos'
                       AND LOWER(@SortDirection) = 'asc' THEN
                      CLM.DOS
              END
             ) ASC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'dos'
                       AND LOWER(@SortDirection) = 'desc' THEN
                      CLM.DOS
              END
             ) DESC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'pat_name_f'
                       AND LOWER(@SortDirection) = 'asc' THEN
                      ACI.FirstName
              END
             ) ASC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'pat_name_f'
                       AND LOWER(@SortDirection) = 'desc' THEN
                      ACI.FirstName
              END
             ) DESC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'prov_name_f'
                       AND LOWER(@SortDirection) = 'asc' THEN
                      AMI.FirstName
              END
             ) ASC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'prov_name_f'
                       AND LOWER(@SortDirection) = 'desc' THEN
                      AMI.FirstName
              END
             ) DESC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'insurancecompanyname'
                       AND LOWER(@SortDirection) = 'asc' THEN
                      IC.Name
              END
             ) ASC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'insurancecompanyname'
                       AND LOWER(@SortDirection) = 'desc' THEN
                      IC.Name
              END
             ) DESC
--(CASE WHEN LOWER(@SortColumn) = 'totalamount' AND LOWER(@SortDirection) = 'asc' THEN TotalAmount END) ASC,
--   (CASE WHEN LOWER(@SortColumn) = 'totalamount' AND LOWER(@SortDirection) = 'desc' THEN TotalAmount END) DESC


END

--OFFSET (@PageNumber) * @PageSize ROWS
--FETCH NEXT @PageSize ROWS ONLY;
--SELECT @TotalCount AS TotalCount;