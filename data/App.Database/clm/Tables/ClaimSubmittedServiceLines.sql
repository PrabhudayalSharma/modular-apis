CREATE TABLE [clm].[ClaimSubmittedServiceLines] (
    [ClaimSubmittedServiceLineId] INT             IDENTITY (1, 1) NOT NULL,
    [ClaimServiceLineId]          INT             NOT NULL,
    [SubmittedClaimId]            INT             NOT NULL,
    [AmountCharged]               DECIMAL (18, 2) NOT NULL,
    [ServiceUnit]                 INT             NOT NULL,
    [ServiceCode]                 NVARCHAR (MAX)  NOT NULL,
    [Modifier1]                   NVARCHAR (MAX)  NULL,
    [Modifier2]                   NVARCHAR (MAX)  NULL,
    [Modifier3]                   NVARCHAR (MAX)  NULL,
    [Modifier4]                   NVARCHAR (MAX)  NULL,
    [CreatedBy]                   INT             CONSTRAINT [df_clm_ClaimSubmittedServiceLines_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                   DATETIME2 (7)   CONSTRAINT [df_clm_ClaimSubmittedServiceLines_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]            NVARCHAR (MAX)  NULL,
    [LastModifiedBy]              INT             NULL,
    [LastModifiedOn]              DATETIME2 (7)   NULL,
    [LastModifiedIpAddress]       NVARCHAR (MAX)  NULL,
    [IsActive]                    BIT             CONSTRAINT [df_clm_ClaimSubmittedServiceLines_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                   BIT             CONSTRAINT [df_clm_ClaimSubmittedServiceLines_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                   INT             NULL,
    [DeletedOn]                   DATETIME2 (7)   NULL,
    [DeletedIpAddress]            NVARCHAR (MAX)  NULL,
    [AuthorizationNumber]         NVARCHAR (MAX)  NULL,
    [DiagnosisCodePointer1]       NVARCHAR (MAX)  NULL,
    [DiagnosisCodePointer2]       NVARCHAR (MAX)  NULL,
    [DiagnosisCodePointer3]       NVARCHAR (MAX)  NULL,
    [DiagnosisCodePointer4]       NVARCHAR (MAX)  NULL,
    [PlaceOfService]              NVARCHAR (MAX)  DEFAULT (N'') NOT NULL,
    CONSTRAINT [PK_ClaimSubmittedServiceLines] PRIMARY KEY CLUSTERED ([ClaimSubmittedServiceLineId] ASC),
    CONSTRAINT [FK_ClaimSubmittedServiceLines_ClaimServiceLine_ClaimServiceLineId] FOREIGN KEY ([ClaimServiceLineId]) REFERENCES [clm].[ClaimServiceLine] ([ClaimServiceLineId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ClaimSubmittedServiceLines_SubmittedClaims_SubmittedClaimId] FOREIGN KEY ([SubmittedClaimId]) REFERENCES [clm].[SubmittedClaims] ([SubmittedClaimId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_ClaimSubmittedServiceLines_SubmittedClaimId]
    ON [clm].[ClaimSubmittedServiceLines]([SubmittedClaimId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_ClaimSubmittedServiceLines_ClaimServiceLineId]
    ON [clm].[ClaimSubmittedServiceLines]([ClaimServiceLineId] ASC);

