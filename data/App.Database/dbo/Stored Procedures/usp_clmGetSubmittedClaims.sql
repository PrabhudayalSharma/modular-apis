CREATE PROCEDURE [dbo].[usp_clmGetSubmittedClaims]
    @OrganizationId INT,
    @PageSize INT = 10,
    @PageNumber INT = 1,
    @ProviderId INT = NULL,
    @PatientId INT = NULL,
    @InsuranceCompanyId INT = NULL,
    @StartDate DATETIME = NULL,
    @SortColumn NVARCHAR(100) = NULL,
    @SortDirection NVARCHAR(4) = NULL,
    @Status NVARCHAR(100) = Null
AS
BEGIN
    SET NOCOUNT ON;


    DECLARE @TotalCount INT;
    DECLARE @TotalAmount DECIMAL(18, 2);

    -- Calculate the total count
    SELECT @TotalCount = COUNT(1)
    FROM [clm].[Claims] CLM
    WHERE CLM.[OrganizationId] = @OrganizationId
          AND (
                  @InsuranceCompanyId IS NULL
                  OR CLM.[ServiceLocationID] = @InsuranceCompanyId
              )
          AND (
                  @StartDate IS NULL
                  OR CLM.[SubmittedDate] >= @StartDate
              );

    -- Calculate the total amount



    -- Retrieve paginated results with filtering
    ; WITH cte 
    AS (SELECT sub.[SubmittedClaimId],
               sub.[ClaimId],
               CLM.[DOS],
               CLM.[AdditionalClaimInfo],
               CLM.[SubmissionType],
               sub.[CreatedOn] AS [SubmittedDate],
               CLM.[ClaimPaymentStatus],
               CLM.[ClaimSettledDate],
               CLM.[AppointmentId],
               SINS.[InsuranceCompanyName] AS [InsuranceCompanyName],
               [dbo].[udf_DecryptText](ACI.[Guid], ACI.[FirstName]) AS [Pat_Name_f],
               [dbo].[udf_DecryptText](ACI.[Guid], ACI.[LastName]) AS [Pat_Name_l],
               AMI.[FirstName] AS [Prov_Name_f],
               AMI.[LastName] AS [Prov_Name_l],
               ACI.[ClientId] AS [PatientId],
               ACI.[MRN] AS [MRN],
               ACS.[InsuranceID] AS [PatientInsuranceId],
               ISNULL(LAST_STATUS.[Status], 'No Status Available') AS [ClaimStatus],
               LAST_STATUS.[ClaimMDId],
               (
                   SELECT ISNULL(SUM(SL.[TotalAmount]), 0)
                   FROM [clm].[ClaimServiceLine] SL
                   WHERE SL.[ClaimId] = CLM.[ClaimId]
               ) AS [TotalAmount],
               (
                   SELECT STUFF(
                          (
                              SELECT ',' + CSL.[ServiceCode]
                              FROM [clm].[ClaimServiceLine] CSL
                              WHERE CSL.[ClaimId] = CLM.[ClaimId]
                                    and [IsPrimary] = 1
                              FOR XML PATH('')
                          ), 1, 1, '')
               ) AS [CptCodes]
        FROM	[clm].[Claims] CLM
				Inner join [clm].[SubmittedClaims] sub
					on sub.[ClaimId] = CLM.[ClaimId]
				LEFT JOIN [pat].[ClientAddressContactInfo] ACA
					ON CLM.[PatientAddressID] = ACA.[ClientAddressContactInfoId]
				LEFT JOIN [pat].[ClientInfo] ACI
					ON CLM.[PatientId] = ACI.[ClientId]
				LEFT JOIN [pat].[ClientInsuranceAndSubscriberInfo] ACS
					ON CLM.[PatientInsuranceId] = ACS.[ClientInsuranceAndSubscriberInfoId]
				LEFT JOIN [org].[OrgMemberInfo] AMI
					ON CLM.[ProviderId] = AMI.[OrgMemberId]
				LEFT JOIN [clm].[InsuranceCompanies] IC
					ON IC.InsuranceCompanyId = ACS.[InsuranceCompanyId]
				--Left Join [clm].[ClaimInsuranceInfo] CINS on CINS.[SubmittedClaimId] =  sub.SubmittedClaimId 
				LEFT Join [clm].[SubmittedClaimInsuranceInfo] SINS
					on SINS.[SubmittedClaimId] = sub.[SubmittedClaimId]
				OUTER APPLY
				(
					SELECT TOP 1
						CUR.Status,
						CUR.ClaimMDId
					FROM [clm].[ClaimUploadResponse] CUR
					WHERE CUR.pcn = sub.SubmittedClaimId
					ORDER BY CUR.ClaimUploadResponseId DESC
				) AS LAST_STATUS
        WHERE	CLM.[OrganizationId] = @OrganizationId
				AND (
						@InsuranceCompanyId IS NULL
						OR ACS.InsuranceCompanyId = @InsuranceCompanyId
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
				AND CLM.[ClaimStatus] = 2
				AND (CLM.IsActive = 1)
				AND (CLM.IsDeleted = 0)
		)
		SELECT	*
		FROM	cte
		WHERE	(@Status IS NULL
					OR cte.ClaimStatus = @Status)
		ORDER BY (CASE
                  WHEN LOWER(@SortColumn) = ''
                       AND LOWER(@SortDirection) = '' THEN
                      SubmittedClaimId
              END
             ) DESC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'claimid'
                       AND LOWER(@SortDirection) = 'asc' THEN
                      ClaimId
              END
             ) ASC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'claimid'
                       AND LOWER(@SortDirection) = 'desc' THEN
                      ClaimId
              END
             ) DESC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'dos'
                       AND LOWER(@SortDirection) = 'asc' THEN
                      DOS
              END
             ) ASC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'dos'
                       AND LOWER(@SortDirection) = 'desc' THEN
                      DOS
              END
             ) DESC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'pat_name_f'
                       AND LOWER(@SortDirection) = 'asc' THEN
                      Pat_Name_f
              END
             ) ASC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'pat_name_f'
                       AND LOWER(@SortDirection) = 'desc' THEN
                      Pat_Name_f
              END
             ) DESC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'prov_name_f'
                       AND LOWER(@SortDirection) = 'asc' THEN
                      Prov_Name_f
              END
             ) ASC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'prov_name_f'
                       AND LOWER(@SortDirection) = 'desc' THEN
                      Prov_Name_f
              END
             ) DESC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'insurancecompany'
                       AND LOWER(@SortDirection) = 'asc' THEN
                      InsuranceCompanyName
              END
             ) ASC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'insurancecompany'
                       AND LOWER(@SortDirection) = 'desc' THEN
                      InsuranceCompanyName
              END
             ) DESC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'submitteddate'
                       AND LOWER(@SortDirection) = 'asc' THEN
                      SubmittedDate
              END
             ) ASC,
             (CASE
                  WHEN LOWER(@SortColumn) = 'submitteddate'
                       AND LOWER(@SortDirection) = 'desc' THEN
                      SubmittedDate
              END
             ) DESC
--   (CASE WHEN LOWER(@SortColumn) = 'status' AND LOWER(@SortDirection) = 'asc' THEN ClaimStatus END) ASC,
--(CASE WHEN LOWER(@SortColumn) = 'status' AND LOWER(@SortDirection) = 'desc' THEN ClaimStatus END) DESC 


--OFFSET (@PageNumber - 1) * @PageSize ROWS
--FETCH NEXT @PageSize ROWS ONLY;
--SELECT @TotalCount AS TotalCount;
END;