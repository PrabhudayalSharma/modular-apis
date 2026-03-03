-- usp_clmGenerateClaimBatchIdForBatchSubmit 13,0,1,'','Batch',1,'20241028591901471','',1
CREATE PROCEDURE [dbo].[usp_clmGenerateClaimBatchIdForBatchSubmit]
(
    @ClaimIds VARCHAR(1000),
    @UserId INT,
    @OrganizationId INT,
    @PayerPreference VARCHAR(20),
    @SubmissionType VARCHAR(20),
    @TotalClaims INT,
    @FileName VARCHAR(250),
    @IpAddress VARCHAR(250),
    @InsuranceTypeId INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Claim837BatchId INT,
            @Claim837ClaimId INT,
            @PayerPreferenceId INT,
            @SubmissionTypeId INT,
            @MinRowNo INT,
            @MaxRowNo INT,
            @ClaimId INT,
            @PatientInsuranceId INT,
            @PatientId INT

    --set @PayerPreferenceId=(select top 1 GlobalCodeId from GlobalCode GC inner join GlobalCodeCategory GCC on GCC.GlobalCodeCategoryID=GC.GlobalCodeCategoryID   
    --      where LOWER(GCC.GlobalCodeCategoryName)='insuranceplantype' and lower(GC.GlobalCodeName)=@PayerPreference and GC.OrganizationId=@OrganizationId)  
    --set @SubmissionTypeId =(select top 1 GlobalCodeId from GlobalCode GC inner join GlobalCodeCategory GCC on GCC.GlobalCodeCategoryID=GC.GlobalCodeCategoryID   
    --      where LOWER(GCC.GlobalCodeCategoryName)='edisubmissiontype' and lower(GC.GlobalCodeName)=@SubmissionType and GC.OrganizationId=@OrganizationId)  
    CREATE TABLE #ClaimTemp
    (
        RowNo INT,
        ClaimId INT
    )

    INSERT INTO #ClaimTemp
    SELECT row_number() OVER (ORDER BY id) AS RowNo,
           item
    FROM [dbo].[SplitString](@ClaimIds, ',')

    BEGIN TRANSACTION;
    --select * from #ClaimTemp
    BEGIN TRY
        -----------Insert new Batch Request -----------------------------  
        INSERT INTO [clm].[BatchClaims]
        (
            OrganizationId,
            SentDate,
            CreatedBy,
            CreatedOn,
            CreatedIpAddress,
            NoOfClaims,
            ClearingHouseId,
            FileName,
            IsActive,
            IsDeleted
        )
        VALUES
        (   @OrganizationId,
            getutcdate(),
            @UserId,
            getutcdate(),
            @IpAddress,
            @TotalClaims,
            (
                SELECT TOP 1
                    ClearingHouseId
                FROM [clm].[ClearingHouse]
                WHERE IsActive = 1
                      AND IsDeleted = 0
            ),
            @FileName,
            1,
            0
        )

        SET @Claim837BatchId = scope_identity()
        SET @MinRowNo =
        (
            SELECT RowNo
            FROM #ClaimTemp
            WHERE RowNo =
            (
                SELECT min(RowNo) FROM #ClaimTemp
            )
        )
        SET @MaxRowNo =
        (
            SELECT RowNo
            FROM #ClaimTemp
            WHERE RowNo =
            (
                SELECT max(RowNo) FROM #ClaimTemp
            )
        )

        WHILE (@MinRowNo <= @MaxRowNo)
        BEGIN
            SET @ClaimId =
            (
                SELECT ClaimId FROM #ClaimTemp WHERE RowNo = @MinRowNo
            )

            SET @PatientId =
            (
                select PatientId from [clm].[Claims] where ClaimId = @ClaimId
            )
            SET @PatientInsuranceId =
            (
                SELECT ClientInsuranceAndSubscriberInfoId
                FROM [pat].[ClientInsuranceAndSubscriberInfo]
                WHERE ClientId = @PatientId
                      and InsuranceTypeId = @InsuranceTypeId
                      and IsActive = 1
            )
            -----------Insert claim for EDI-------------------------------  
            INSERT INTO [clm].[SubmittedClaims]
            (
                BatchClaimId,
                ClaimId,
                CreatedBy,
                CreatedOn,
                CreatedIpAddress,
                PatientInsuranceId,
                IsActive,
                IsDeleted,
                InsuranceTypeId
            )
            VALUES
            (@Claim837BatchId, @ClaimId, @UserId, getutcdate(), @IpAddress, @PatientInsuranceId, 1, 0, @InsuranceTypeId)

            SET @Claim837ClaimId = scope_identity()

            -----------Insert Claim Insurance details-------------------------------------
            INSERT INTO [clm].[SubmittedClaimInsuranceInfo]
            (
                [ClaimInsuranceInfoId],
                [SubmittedClaimId],
                [InsuranceCompanyName],
                [InsuranceCompanyAddress],
                [InsuranceID],
                [InsuranceEndDate],
                [InsuranceIssueDate],
                [InsuranceGroupName],
                [InsurancePlanName],
                [InsuranceIdNumber],
                [PrimaryInsuranceNotes],
                [IsAndInsuredPersonSame],
                [InsuranceTypeId],
                [Copay],
                [Coinsurance],
                [Deductible],
                [InsuranceCompanyId]
            )
            SELECT [ClaimInsuranceInfoId],
                   @Claim837ClaimId,
                   [InsuranceCompanyName],
                   [InsuranceCompanyAddress],
                   [InsuranceID],
                   [InsuranceEndDate],
                   [InsuranceIssueDate],
                   [InsuranceGroupName],
                   [InsurancePlanName],
                   [InsuranceIdNumber],
                   [PrimaryInsuranceNotes],
                   [IsAndInsuredPersonSame],
                   [InsuranceTypeId],
                   [Copay],
                   [Coinsurance],
                   [Deductible],
                   [InsuranceCompanyId]
            FROM [clm].[ClaimInsuranceInfo]
            WHERE claimId = @ClaimId
                  AND InsuranceTypeId = @InsuranceTypeId
                  and IsActive = 1;

            UPDATE [clm].[ClaimInsuranceInfo]
            SET lastSubmittedOn = GETUTCDATE()
            --[SubmittedClaimId] = @Claim837ClaimId
            WHERE claimId = @ClaimId
                  AND InsuranceTypeId = @InsuranceTypeId;

            -----------Insert service line for claims for EDI  
            INSERT INTO [clm].[ClaimSubmittedServiceLines]
            (
                SubmittedClaimId,
                ClaimServiceLineId,
                AmountCharged,
                ServiceUnit,
                ServiceCode,
                Modifier1,
                Modifier2,
                Modifier3,
                Modifier4,
                DiagnosisCodePointer1,
                DiagnosisCodePointer2,
                DiagnosisCodePointer3,
                DiagnosisCodePointer4,
                CreatedBy,
                CreatedOn,
                CreatedIpAddress,
                IsActive,
                IsDeleted,
                PlaceOfService
            )
            SELECT @Claim837ClaimId,
                   ClaimServiceLineId,
                   Rate,
                   Quantity,
                   ServiceCode,
                   Modifier1,
                   Modifier2,
                   Modifier3,
                   Modifier4,
                   DiagnosisCodePointer1,
                   DiagnosisCodePointer2,
                   DiagnosisCodePointer3,
                   DiagnosisCodePointer4,
                   @UserId,
                   GETUTCDATE(),
                   @IpAddress,
                   1,
                   0,
                   PlaceOfService
            FROM [clm].[ClaimServiceLine]
            WHERE ClaimId = @ClaimId
                  AND IsActive = 1
                  AND IsDeleted = 0;

            SET @MinRowNo = @MinRowNo + 1
        END

        --SELECT ERROR_MESSAGE() AS Error

        COMMIT TRANSACTION;

    END TRY
    BEGIN CATCH
        SET @Claim837BatchId = 0
        SELECT ERROR_MESSAGE() AS Error -- Rollback the transaction in case of an error        
        ROLLBACK TRANSACTION;

    END CATCH

    --select @Claim837BatchId as ClaimBatchId  
    SELECT ClaimBatchId = @Claim837BatchId,
           SubmittedClaimIds =
           (
               SELECT SubmittedClaimId,
                      ClaimId,
                      ClaimSubmittedServiceLinesIds =
                      (
                          SELECT ClaimSubmittedServiceLineId,
                                 ClaimServiceLineId
                          FROM [clm].[ClaimSubmittedServiceLines] CSL
                          WHERE CSL.SubmittedClaimId = SC.SubmittedClaimId
                          FOR JSON AUTO
                      )
               FROM [clm].[SubmittedClaims] SC
               WHERE SC.BatchClaimId = @Claim837BatchId
               FOR JSON AUTO
           )
    FROM [clm].[SubmittedClaims]
    WHERE BatchClaimId = @Claim837BatchId;
END