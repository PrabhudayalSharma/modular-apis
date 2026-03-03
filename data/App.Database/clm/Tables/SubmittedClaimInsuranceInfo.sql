CREATE TABLE [clm].[SubmittedClaimInsuranceInfo] (
    [SubmittedClaimInsuranceInfoId] INT             IDENTITY (1, 1) NOT NULL,
    [ClaimInsuranceInfoId]          INT             NULL,
    [SubmittedClaimId]              INT             NULL,
    [InsuranceCompanyName]          VARCHAR (100)   NULL,
    [InsuranceCompanyAddress]       VARCHAR (100)   NULL,
    [InsuranceID]                   VARCHAR (100)   NULL,
    [InsuranceEndDate]              DATETIME2 (7)   NULL,
    [InsuranceIssueDate]            DATETIME2 (7)   NULL,
    [InsuranceGroupName]            VARCHAR (50)    NOT NULL,
    [InsurancePlanName]             VARCHAR (100)   NOT NULL,
    [InsuranceIdNumber]             NVARCHAR (MAX)  NOT NULL,
    [PrimaryInsuranceNotes]         NVARCHAR (MAX)  NOT NULL,
    [IsAndInsuredPersonSame]        BIT             NULL,
    [InsuranceTypeId]               INT             NOT NULL,
    [Copay]                         DECIMAL (18, 2) NULL,
    [Coinsurance]                   DECIMAL (18, 2) NULL,
    [Deductible]                    BIT             NULL,
    [InsuranceCompanyId]            INT             NOT NULL,
    [CreatedBy]                     INT             CONSTRAINT [df_clm_SubmittedClaimInsuranceInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedIpAddress]              NVARCHAR (MAX)  NULL,
    [CreatedOn]                     DATETIME2 (7)   CONSTRAINT [df_clm_SubmittedClaimInsuranceInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [DeletedBy]                     INT             NULL,
    [DeletedIpAddress]              NVARCHAR (MAX)  NULL,
    [DeletedOn]                     DATETIME2 (7)   NULL,
    [IsActive]                      BIT             CONSTRAINT [df_clm_SubmittedClaimInsuranceInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                     BIT             CONSTRAINT [df_clm_SubmittedClaimInsuranceInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]                INT             NULL,
    [LastModifiedIpAddress]         NVARCHAR (MAX)  NULL,
    [LastModifiedOn]                DATETIME2 (7)   NULL,
    CONSTRAINT [PK_SubmittedClaimInsuranceInfo] PRIMARY KEY CLUSTERED ([SubmittedClaimInsuranceInfoId] ASC),
    CONSTRAINT [FK_SubmittedClaimInsuranceInfo_ClaimInsuranceInfo_ClaimInsuranceInfoId] FOREIGN KEY ([ClaimInsuranceInfoId]) REFERENCES [clm].[ClaimInsuranceInfo] ([ClaimInsuranceInfoId]),
    CONSTRAINT [FK_SubmittedClaimInsuranceInfo_SubmittedClaims_SubmittedClaimId] FOREIGN KEY ([SubmittedClaimId]) REFERENCES [clm].[SubmittedClaims] ([SubmittedClaimId])
);








GO
CREATE NONCLUSTERED INDEX [IX_SubmittedClaimInsuranceInfo_SubmittedClaimId]
    ON [clm].[SubmittedClaimInsuranceInfo]([SubmittedClaimId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_SubmittedClaimInsuranceInfo_ClaimInsuranceInfoId]
    ON [clm].[SubmittedClaimInsuranceInfo]([ClaimInsuranceInfoId] ASC);

