CREATE PROCEDURE [dbo].[usp_clmGetClaimResponseMessages] @ClaimMDId int
AS
BEGIN

    declare @claimmd_id int;

    --set @claimmd_id = (Select ClaimMDId from [clm].[ClaimUploadResponse] where ClaimMDId = @ClaimMDId);  

    select top 1
        *,
        SINS.InsuranceCompanyName,
        SC.CreatedOn as SubmittedDate
    from [clm].[ClaimResponse] rs
        inner join [clm].[SubmittedClaims] SC
            on SC.SubmittedClaimId = rs.pcn
        inner join [clm].[SubmittedClaimInsuranceInfo] SINS
            on SINS.SubmittedClaimId = rs.pcn

    -- inner join [clm].[ClaimInsuranceInfo] CI on  CI.PatientInsuranceId=SC.PatientInsuranceId and CI.CLaimId =SC.ClaimId and CI.InsuranceTypeId =SC.InsuranceTypeId and CI.[SubmittedClaimId] = rs.pcn
    Where rs.claimmd_id = @ClaimMDId;

    select M.*
    from [clm].[ClaimResponse] CR
        join [clm].[ClaimResponseMessage] M
            on M.claimmd_id = CR.claimmd_id
    where CR.claimmd_id = @ClaimMDId
    ORDER BY M.response_time DESC;

END