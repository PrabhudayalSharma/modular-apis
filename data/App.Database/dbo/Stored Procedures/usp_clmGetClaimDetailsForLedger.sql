-- =============================================  
-- Author:  <Author,,Name>  
-- Create date: <Create Date,,>  
-- Description: <Description,,>  
-- =============================================  
--[dbo].[usp_clmGetClaimDetailsForLedger] 21, '', '', 1494, '', 1000, 1, null, null, null  
CREATE PROCEDURE [dbo].[usp_clmGetClaimDetailsForLedger] (
	@OrganizationId INT
	, @SortColumn VARCHAR(50) = ''
	, @SortOrder VARCHAR(5) = ''
	, @PatientId INT
	, @ClaimBalanceStatus VARCHAR(100) = ''
	, @PageSize INT
	, @PageNumber INT
	, @StartDate DATETIME
	, @EndDate DATETIME
	, @ClaimStatus VARCHAR(50)
	)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @TotalInsuranceBalance DECIMAL(18, 2);
	DECLARE @TotalPatientBalance DECIMAL(18, 2);

	WITH cte (
		ClaimId
		,DOS
		,ClaimStatus
		,ServiceCode
		,ProviderName
		,TotalAmount
		,InsurancePayments
		,InsuranceAdjustments
		,PatientPayments
		,PatientResponsibility
		,PatientAdjustments
		,AppointmentId
		,IsPatientResponsible
		,TotalBalance
		,InsuranceBalance
		,PatientBalance
		,SelfPay
		,RowNumber
		,UpdatedClaimStatus
		,SubmittedStatus
		,ClaimMDId
		
		)
	AS (
		SELECT CLM.ClaimId
			,CLM.DOS
			,MCS.StatusName
			,(
				SELECT TOP 1 CSL.ServiceCode
				FROM [clm].[ClaimServiceLine] CSL
				WHERE CSL.ClaimId = CLM.ClaimId
					AND CSL.isPrimary = 1
				) AS ServiceCode
			,(AMI.FirstName + ' ' + AMI.LastName)
			,(select [dbo].[udf_clmGetChargeAmount](CLM.ClaimId, 'claims')) AS TotalAmount
			,(
				SELECT [dbo].[udf_clmGetPaymentForPatientLedger](CLM.ClaimId, 'claims', 'insurance')
				) AS InsurancePayments
			,(
				SELECT (
						(
							SELECT [dbo].udf_clmGetAdjMinusForPatientLedger(CLM.ClaimId, 'claims', 'insurance')
							) - (
							SELECT [dbo].udf_clmGetAdjPlusForPatientLedger(CLM.ClaimId, 'claims', 'insurance')
							)
						)
				) AS InsuranceAdjustments
			,(
				SELECT [dbo].[udf_clmGetPaymentForPatientLedger](CLM.ClaimId, 'claims', 'patient')
				) AS PatientPayments
			,(
				SELECT [dbo].[udf_clmGetPatientResponsibility](CLM.ClaimId, 'claims', 'patient')
				) AS PatientResponsibility
			,(
				SELECT (
						(
							SELECT [dbo].udf_clmGetAdjMinusForPatientLedger(CLM.ClaimId, 'claims', 'patient')
							) - (
							SELECT [dbo].udf_clmGetAdjPlusForPatientLedger(CLM.ClaimId, 'claims', 'patient')
							)
						)
				) AS PatientAdjustments
			,CLM.AppointmentId
			,NULL
			,(
				SELECT [dbo].[udf_clmGetBalances](CLM.ClaimId, 'claims', 'total')
				) AS TotalBalance
			,(
				SELECT [dbo].[udf_clmGetBalances](CLM.ClaimId, 'claims', 'insurance')
				) AS InsuranceBalance
			,(
				SELECT [dbo].[udf_clmGetBalances](CLM.ClaimId, 'claims', 'patient')
				) AS PatientBalance
			,CLM.isPatientResponsible AS SelfPay
			,ROW_NUMBER() OVER (
				ORDER BY CASE 
						WHEN LOWER(@SortColumn) = ''
							AND LOWER(@SortOrder) = ''
							THEN CLM.ClaimId
						END DESC
					,CASE 
						WHEN LOWER(@SortColumn) = 'paymentId'
							AND LOWER(@SortOrder) = 'asc'
							THEN CLM.ClaimId
						END ASC
					,CASE 
						WHEN LOWER(@SortColumn) = 'paymentId'
							AND LOWER(@SortOrder) = 'desc'
							THEN CLM.ClaimId
						END DESC
					,CASE 
						WHEN LOWER(@SortColumn) = 'dos'
							AND LOWER(@SortOrder) = 'asc'
							THEN CLM.DOS
						END ASC
					,CASE 
						WHEN LOWER(@SortColumn) = 'dos'
							AND LOWER(@SortOrder) = 'desc'
							THEN CLM.DOS
						END DESC
					--CASE WHEN LOWER(@SortColumn) = 'totalCharge' AND LOWER(@SortOrder) = 'asc' THEN era.TotalCharge END ASC,    
					--CASE WHEN LOWER(@SortColumn) = 'totalCharge' AND LOWER(@SortOrder) = 'desc' THEN era.TotalCharge END DESC   
					--CASE WHEN LOWER(@SortColumn) = 'balance' AND LOWER(@SortOrder) = 'asc' THEN PatientResponsibility END ASC,    
					--CASE WHEN LOWER(@SortColumn) = 'balance' AND LOWER(@SortOrder) = 'desc' THEN PatientResponsibility END DESC  
				) AS RowNumber
			,CASE 
				WHEN MCS.StatusName = 'EDI Response'
					OR CLM.isPatientResponsible = 1
					THEN CASE 
							WHEN (
									SELECT [dbo].[udf_clmGetBalances](CLM.ClaimId, 'claims', 'total')
									) <= 0
								THEN 'Settled'
							ELSE 'Outstanding_Balance'
							END
				ELSE CASE 
						WHEN (
								SELECT [dbo].[udf_clmGetBalances](CLM.ClaimId, 'claims', 'total')
								) <= 0
							THEN 'Settled'
						ELSE MCS.StatusName
						END
				END AS UpdatedClaimStatus
				,ISNULL(LAST_STATUS.Status, 'No Status Available') AS SubmittedStatus,
		 LAST_STATUS.ClaimMDId 

				
		FROM [clm].[ClaimServiceLine] CSL
		INNER JOIN [clm].[Claims] CLM ON CLM.ClaimId = CSL.ClaimId --and CLM.IsDeleted=0 and CLM.IsActive=1   
		--Inner join [clm].SubmittedClaims sub on sub.ClaimId = CLM.ClaimId
		INNER JOIN [org].[OrgMemberInfo] AMI ON AMI.OrgMemberId = CLM.ProviderId
		INNER JOIN [mst].[MasterClaimStatus] MCS ON MCS.MasterClaimStatusId = CLM.ClaimStatus
		OUTER APPLY (
    SELECT TOP 1 CUR.Status, CUR.ClaimMDId
    FROM [clm].[ClaimUploadResponse] CUR
	Inner Join [clm].[SubmittedClaims] sub on CUR.pcn = sub.SubmittedClaimId
    WHERE CUR.ClaimId =CLM.ClaimId 
    ORDER BY CUR.ClaimUploadResponseId DESC
) AS LAST_STATUS
		WHERE CLM.OrganizationId = @OrganizationId
			AND (
				CLM.PatientId = @PatientId
				OR @PatientId IS NULL
				)
			AND CLM.IsActive = 1
			AND CLM.IsDeleted = 0
			AND (
				CLM.DOS >= @StartDate
				OR @StartDate IS NULL
				)
			AND (
				CLM.DOS <= @EndDate
				OR @EndDate IS NULL
				) --and CSL.IsDeleted=0 and CSL.IsActive=1   
		GROUP BY CLM.ClaimId
			,AMI.FirstName
			,AMI.LastName
			,MCS.StatusName
			,CLM.DOS
			,CLM.AppointmentId
			,CLM.isPatientResponsible,LAST_STATUS.Status,ClaimMDId
		)
	SELECT ClaimId
		,DOS
		,UpdatedClaimStatus AS ClaimStatus
		,ServiceCode AS CPT
		,TotalAmount AS TotalCharge
		,InsurancePayments AS InsurancePaid
		,InsuranceAdjustments AS InsuranceAdjustments
		,PatientPayments AS PatientPaid
		,ProviderName
		,PatientAdjustments
		,RowNumber AS TotalRecords
		,AppointmentId
		,IsPatientResponsible
		,TotalBalance
		,InsuranceBalance
		,PatientBalance
		,SUM(InsuranceBalance) OVER () AS TotalInsuranceBalance
		,SUM(PatientBalance) OVER () AS TotalPatientBalance
		,SUM(TotalBalance) OVER () AS AllBalance
		,SelfPay
		,SubmittedStatus
	FROM cte
	WHERE (
			UpdatedClaimStatus = @ClaimStatus
			OR @ClaimStatus IS NULL
			)
	--AND RowNumber BETWEEN (@PageNumber - 1) * @PageSize + 1 AND @PageNumber * @PageSize  
	ORDER BY (
			CASE 
				WHEN LOWER(@SortColumn) = ''
					AND LOWER(@SortOrder) = ''
					THEN ClaimId
				END
			) DESC
		,(
			CASE 
				WHEN LOWER(@SortColumn) = 'claimid'
					AND LOWER(@SortOrder) = 'asc'
					THEN ClaimId
				END
			) ASC
		,(
			CASE 
				WHEN LOWER(@SortColumn) = 'claimid'
					AND LOWER(@SortOrder) = 'desc'
					THEN ClaimId
				END
			) DESC
		,(
			CASE 
				WHEN LOWER(@SortColumn) = 'dos'
					AND LOWER(@SortOrder) = 'asc'
					THEN DOS
				END
			) ASC
		,(
			CASE 
				WHEN LOWER(@SortColumn) = 'dos'
					AND LOWER(@SortOrder) = 'desc'
					THEN DOS
				END
			) DESC
		,(
			CASE 
				WHEN LOWER(@SortColumn) = 'providername'
					AND LOWER(@SortOrder) = 'asc'
					THEN ProviderName
				END
			) ASC
		,(
			CASE 
				WHEN LOWER(@SortColumn) = 'providername'
					AND LOWER(@SortOrder) = 'desc'
					THEN ProviderName
				END
			) DESC
		,(
			CASE 
				WHEN LOWER(@SortColumn) = 'totalCharge'
					AND LOWER(@SortOrder) = 'asc'
					THEN TotalAmount
				END
			) ASC
		,(
			CASE 
				WHEN LOWER(@SortColumn) = 'totalCharge'
					AND LOWER(@SortOrder) = 'desc'
					THEN TotalAmount
				END
			) DESC
END