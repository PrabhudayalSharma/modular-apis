CREATE TABLE [clm].[ClaimInsuranceInfo] (
    [ClaimInsuranceInfoId]    INT             IDENTITY (1, 1) NOT NULL,
    [PatientInsuranceId]      INT             NULL,
    [ClaimId]                 INT             NULL,
    [InsuranceCompanyName]    VARCHAR (100)   NULL,
    [InsuranceCompanyAddress] VARCHAR (100)   NULL,
    [InsuranceID]             VARCHAR (100)   NULL,
    [InsuranceEndDate]        DATETIME2 (7)   NULL,
    [InsuranceIssueDate]      DATETIME2 (7)   NULL,
    [InsuranceGroupName]      VARCHAR (50)    NOT NULL,
    [InsurancePlanName]       VARCHAR (100)   NOT NULL,
    [InsuranceIdNumber]       NVARCHAR (MAX)  NOT NULL,
    [PrimaryInsuranceNotes]   NVARCHAR (MAX)  NOT NULL,
    [IsAndInsuredPersonSame]  BIT             NULL,
    [InsuranceTypeId]         INT             NOT NULL,
    [Copay]                   DECIMAL (18, 2) NULL,
    [Coinsurance]             DECIMAL (18, 2) NULL,
    [Deductible]              BIT             NULL,
    [InsuranceCompanyId]      INT             NOT NULL,
    [LastSubmittedOn]         DATETIME2 (7)   NULL,
    [CreatedBy]               INT             CONSTRAINT [df_clm_ClaimInsuranceInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedIpAddress]        NVARCHAR (MAX)  NULL,
    [CreatedOn]               DATETIME2 (7)   CONSTRAINT [df_clm_ClaimInsuranceInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [DeletedBy]               INT             NULL,
    [DeletedIpAddress]        NVARCHAR (MAX)  NULL,
    [DeletedOn]               DATETIME2 (7)   NULL,
    [IsActive]                BIT             CONSTRAINT [df_clm_ClaimInsuranceInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]               BIT             CONSTRAINT [df_clm_ClaimInsuranceInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]          INT             NULL,
    [LastModifiedIpAddress]   NVARCHAR (MAX)  NULL,
    [LastModifiedOn]          DATETIME2 (7)   NULL,
    CONSTRAINT [PK_ClaimInsuranceInfo] PRIMARY KEY CLUSTERED ([ClaimInsuranceInfoId] ASC),
    CONSTRAINT [FK_ClaimInsuranceInfo_Claims_ClaimId] FOREIGN KEY ([ClaimId]) REFERENCES [clm].[Claims] ([ClaimId]),
    CONSTRAINT [FK_ClaimInsuranceInfo_ClientInsuranceAndSubscriberInfo_PatientInsuranceId] FOREIGN KEY ([PatientInsuranceId]) REFERENCES [pat].[ClientInsuranceAndSubscriberInfo] ([ClientInsuranceAndSubscriberInfoId])
);








GO
CREATE NONCLUSTERED INDEX [IX_ClaimInsuranceInfo_PatientInsuranceId]
    ON [clm].[ClaimInsuranceInfo]([PatientInsuranceId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_ClaimInsuranceInfo_ClaimId]
    ON [clm].[ClaimInsuranceInfo]([ClaimId] ASC);

