CREATE PROCEDURE [dbo].[usp_clmDeleteClaimServiceLinesByClaimId]
    @ClaimId INT,
    @InsuranceCompanyId INT,
    @DOS DATETIME2,
    @billAddress NVARCHAR(max),
    @billCity NVARCHAR(100),
    @billName NVARCHAR(max),
    @billNpi NVARCHAR(100),
    @billState NVARCHAR(100),
    @billStateId INT,
    @billTaxid NVARCHAR(100),
    @billzip NVARCHAR(100),
    @diag_1 NVARCHAR(100),
    @diag_2 NVARCHAR(100),
    @diag_3 NVARCHAR(100),
    @diag_4 NVARCHAR(100),
    @IsChangeName BIT,
    @insuredsAddress NVARCHAR(max),
    @insuredsCity NVARCHAR(100),
    @insuredsFName NVARCHAR(100),
    @insuredsLName NVARCHAR(100),
    @insuredsMName NVARCHAR(100),
    @insurednumber NVARCHAR(100),
    @insuredsStateId INT,
    @insuredsstate NVARCHAR(100),
    @insuredsZip NVARCHAR(100),
    @relation INT,
    @patientAddress NVARCHAR(max),
    @patientCity NVARCHAR(100),
    @clientdob NVARCHAR(max),
    @clientLName NVARCHAR(100),
    @clientMName NVARCHAR(100),
    @clientFName NVARCHAR(100),
    @patientStateId INT,
    @genderExpressionId INT,
    @patientstate NVARCHAR(100),
    @patientZip NVARCHAR(50),
    @providerFName NVARCHAR(100),
    @providerLName NVARCHAR(100),
    @providerMName NVARCHAR(100),
    @providerNPI NVARCHAR(100),
    @providertaxId NVARCHAR(100),
    --   @TaxId NVARCHAR(50) = NULL,
    --   @StreetAddress NVARCHAR(100) = NULL,
    --   @City NVARCHAR(50) = NULL,
    --   @ZipCode NVARCHAR(20) = NULL,
    --   @NPI NVARCHAR(50) = NULL,
    --@PatientInsuranceId NVARCHAR(50) = NULL,
    --@PatientName nvarchar(max),
    @DOB nvarchar(max)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ProviderId INT = (
                                  SELECT ProviderId
                                  FROM [clm].[Claims]
                                  WHERE [ClaimId] = @ClaimId
                              );
    DECLARE @ClientId INT = (
                                SELECT PatientId FROM [clm].Claims WHERE ClaimId = @ClaimId
                            );
    DECLARE @OrganizationId INT = (
                                      SELECT OrganizationId
                                      FROM [clm].Claims
                                      WHERE ClaimId = @ClaimId
                                  );
    DECLARE @PatientInsuranceId INT = (
                                          SELECT PatientInsuranceId
                                          FROM [clm].Claims
                                          WHERE ClaimId = @ClaimId
                                      );

    -- Update patient info
    UPDATE [pat].[ClientInfo]
    SET DOB = @clientdob,
        FirstName = ISNULL(@clientFName, FirstName),
        LastName = ISNULL(@clientLName, LastName),
        MiddleInitail = ISNULL(@clientMName, MiddleInitail),
        GenderExpressionId = ISNULL(@genderExpressionId, GenderExpressionId)
    --FirstName = Case When @IsChangeName = 1 then @PatientName else FirstName end
    WHERE ClientId = @ClientId

    UPDATE [pat].[ClientAddressContactInfo]
    SET PrimaryAddress = ISNULL(@patientAddress, PrimaryAddress),
        CityName = ISNULL(@patientCity, CityName),
        StateId = ISNULL(@patientStateId, @patientStateId),
        ZipCode = ISNULL(@patientZip, ZipCode)
    WHERE ClientId = @ClientId

    -- Update AgencyMemberInfo
    UPDATE [org].[OrgMemberInfo]
    SET TaxIdOrSSN = ISNULL(@providertaxId, TaxIdOrSSN),
        FirstName = ISNULL(@providerFName, FirstName),
        LastName = ISNULL(@providerLName, LastName),
        MiddleName = ISNULL(@providerMName, MiddleName)
    WHERE OrgMemberId = @ProviderId;

    -- Update AgencyMemberContactInfo
    --UPDATE [org].[OrgMemberContactInfo]
    --SET StreetAddress = ISNULL(@StreetAddress, StreetAddress),
    --    City = ISNULL(@City, City),
    --    ZipCode = ISNULL(@ZipCode, ZipCode)
    --WHERE AgencyMemberId = @ProviderId;
    -- Update AgencyMemberEducationAndCred
    UPDATE [org].[OrgMemberEducationAndCred]
    SET NPI = ISNULL(@providerNPI, NPI)
    WHERE OrgMemberId = @ProviderId;

    -- Update billing provider
    UPDATE [org].[OrgFacilitiesSetupInfo]
    SET TaxId = ISNULL(@billTaxid, TaxId),
        StreetAddress1 = ISNULL(@billAddress, StreetAddress1),
        City = ISNULL(@billCity, City),
        STATE = ISNULL(@billStateId, STATE),
        ZipCode = ISNULL(@billzip, ZipCode),
        NPI2 = ISNULL(@billNpi, NPI2),
        PracticeName = ISNULL(@billName, PracticeName)
    WHERE OrganizationId = @OrganizationId

    -- Delete ClaimServiceLine
    DELETE FROM [clm].[ClaimServiceLine]
    WHERE [ClaimId] = @ClaimId;

    -- Update PatientInsuranceId in Claims table
    UPDATE [clm].Claims
    SET
        --PatientInsuranceId = @InsuranceCompanyId,
        DOS = @DOS,
        PatNameForIns = @clientFName
    WHERE [clm].[Claims].[ClaimId] = @ClaimId;

    --update Insurance 
    UPDATE [pat].[InsuredPersonDetails]
    SET RelationshipId = ISNULL(@relation, RelationshipId),
        InsuredPersonAddress = ISNULL(@insuredsAddress, InsuredPersonAddress),
        StateId = ISNULL(@insuredsStateId, StateId),
        InsuredPersonLastName = ISNULL(@insuredsLName, InsuredPersonLastName),
        ZipCode = ISNULL(@insuredsZip, ZipCode),

        --   InsuredPersonBirthDate = @ins,  
        InsuredPersonFirstName = ISNULL(@insuredsFName, InsuredPersonFirstName),
        InsuredPersonMiddleName = ISNULL(@insuredsMName, InsuredPersonMiddleName),
        --    InsuredPersonGenderId = @ijns,  
        CityName = ISNULL(@insuredsCity, CityName)
    WHERE ClientInsuranceAndSubscriberInfoId = @PatientInsuranceId

    UPDATE [pat].[ClientInsuranceAndSubscriberInfo]
    SET InsuranceCompanyId = @InsuranceCompanyId,
        InsuranceID = @insurednumber
    WHERE ClientId = @ClientId
          AND InsuranceTypeId = 1;
END;








/*

EXEC [dbo].[DeleteClaimServiceLinesByClaimId]
    @ClaimId = 123, 
    @InsuranceCompanyId = 456, 
    @DOS = '2024-09-26', 
    @billAddress = '123 Main St',
    @billCity = 'New York', 
    @billName = 'Billing Company',
    @billNpi = '1234567890', 
    @billState = 'NY',
    @billStateId = 1, 
    @billTaxid = '987654321', 
    @billzip = '10001', 
    @diag_1 = 'Diagnosis 1', 
    @diag_2 = 'Diagnosis 2', 
    @diag_3 = 'Diagnosis 3',
    @diag_4 = 'Diagnosis 4', 
    @IsChangeName = 0, 
    @insuredsAddress = '456 Insured St',
    @insuredsCity = 'Los Angeles', 
    @insuredsFName = 'John', 
    @insuredsLName = 'Doe', 
    @insuredsMName = 'A', 
    @insurednumber = 'INS123456',
    @insuredsStateId = 2, 
    @insuredsstate = 'CA',
    @insuredsZip = '90001', 
    @relation = 1, 
    @patientAddress = '789 Patient St', 
    @patientCity = 'Miami', 
    @clientdob = '1980-01-01', 
    @clientLName = 'Smith', 
    @clientMName = 'B', 
    @clientFName = 'Jane', 
    @patientStateId = 3, 
    @genderExpressionId = 1, 
    @patientstate = 'FL',
    @patientZip = '33101', 
    @providerFName = 'Dr. Adam', 
    @providerLName = 'Johnson', 
    @providerMName = 'X',
    @providerNPI = '9876543210',
    @providertaxId = '123456789', 
    @DOB = '1990-05-15' 







*/