CREATE TABLE [clm].[SubmittedClaims] (
    [SubmittedClaimId]      INT            IDENTITY (1, 1) NOT NULL,
    [BatchClaimId]          INT            NULL,
    [ClaimId]               INT            NULL,
    [PatientInsuranceId]    INT            NULL,
    [CreatedBy]             INT            CONSTRAINT [df_clm_SubmittedClaims_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_clm_SubmittedClaims_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_clm_SubmittedClaims_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_clm_SubmittedClaims_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [PatNameForIns]         NVARCHAR (MAX) NULL,
    [InsuranceTypeId]       INT            NULL,
    CONSTRAINT [PK_SubmittedClaims] PRIMARY KEY CLUSTERED ([SubmittedClaimId] ASC),
    CONSTRAINT [FK_SubmittedClaims_BatchClaims_BatchClaimId] FOREIGN KEY ([BatchClaimId]) REFERENCES [clm].[BatchClaims] ([BatchClaimId]),
    CONSTRAINT [FK_SubmittedClaims_Claims_ClaimId] FOREIGN KEY ([ClaimId]) REFERENCES [clm].[Claims] ([ClaimId]),
    CONSTRAINT [FK_SubmittedClaims_ClientInsuranceAndSubscriberInfo_PatientInsuranceId] FOREIGN KEY ([PatientInsuranceId]) REFERENCES [pat].[ClientInsuranceAndSubscriberInfo] ([ClientInsuranceAndSubscriberInfoId])
);








GO
CREATE NONCLUSTERED INDEX [IX_SubmittedClaims_PatientInsuranceId]
    ON [clm].[SubmittedClaims]([PatientInsuranceId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_SubmittedClaims_ClaimId]
    ON [clm].[SubmittedClaims]([ClaimId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_SubmittedClaims_BatchClaimId]
    ON [clm].[SubmittedClaims]([BatchClaimId] ASC);

