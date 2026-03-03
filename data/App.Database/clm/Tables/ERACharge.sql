CREATE TABLE [clm].[ERACharge] (
    [ERAChargeId]           INT             IDENTITY (1, 1) NOT NULL,
    [ChgId]                 NVARCHAR (MAX)  NULL,
    [FromDos]               DATETIME2 (7)   NOT NULL,
    [Mod4]                  NVARCHAR (MAX)  NULL,
    [Paid]                  DECIMAL (18, 2) NULL,
    [Allowed]               DECIMAL (18, 2) NULL,
    [ProcCode]              NVARCHAR (MAX)  NULL,
    [ChargeAmt]             DECIMAL (18, 2) NULL,
    [ThruDos]               NVARCHAR (MAX)  NULL,
    [Mod1]                  NVARCHAR (MAX)  NULL,
    [Mod3]                  NVARCHAR (MAX)  NULL,
    [Mod2]                  NVARCHAR (MAX)  NULL,
    [Units]                 INT             NULL,
    [ERAClaimId]            INT             NULL,
    [CreatedBy]             INT             CONSTRAINT [df_clm_ERACharge_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX)  NULL,
    [CreatedOn]             DATETIME2 (7)   CONSTRAINT [df_clm_ERACharge_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [DeletedBy]             INT             NULL,
    [DeletedIpAddress]      NVARCHAR (MAX)  NULL,
    [DeletedOn]             DATETIME2 (7)   NULL,
    [IsActive]              BIT             CONSTRAINT [df_clm_ERACharge_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT             CONSTRAINT [df_clm_ERACharge_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]        INT             NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX)  NULL,
    [LastModifiedOn]        DATETIME2 (7)   NULL,
    CONSTRAINT [PK_ERACharge] PRIMARY KEY CLUSTERED ([ERAChargeId] ASC),
    CONSTRAINT [FK_ERACharge_ERAClaim_ERAClaimId] FOREIGN KEY ([ERAClaimId]) REFERENCES [clm].[ERAClaim] ([ERAClaimId])
);






GO
CREATE NONCLUSTERED INDEX [IX_ERACharge_ERAClaimId]
    ON [clm].[ERACharge]([ERAClaimId] ASC);

