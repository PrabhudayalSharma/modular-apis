CREATE TABLE [clm].[ERAClaim] (
    [ERAClaimId]            INT             IDENTITY (1, 1) NOT NULL,
    [FromDos]               DATETIME2 (7)   NOT NULL,
    [TotalPaid]             DECIMAL (18, 2) NULL,
    [ThruDos]               NVARCHAR (MAX)  NULL,
    [CrossoverCarrier]      NVARCHAR (MAX)  NULL,
    [StatusCode]            NVARCHAR (MAX)  NULL,
    [PayerIcn]              NVARCHAR (MAX)  NULL,
    [CrossoverId]           NVARCHAR (MAX)  NULL,
    [Pcn]                   INT             NULL,
    [TotalCharge]           DECIMAL (18, 2) NULL,
    [PaymentId]             INT             NULL,
    [CreatedBy]             INT             CONSTRAINT [df_clm_ERAClaim_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX)  NULL,
    [CreatedOn]             DATETIME2 (7)   CONSTRAINT [df_clm_ERAClaim_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [DeletedBy]             INT             NULL,
    [DeletedIpAddress]      NVARCHAR (MAX)  NULL,
    [DeletedOn]             DATETIME2 (7)   NULL,
    [IsActive]              BIT             CONSTRAINT [df_clm_ERAClaim_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT             CONSTRAINT [df_clm_ERAClaim_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]        INT             NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX)  NULL,
    [LastModifiedOn]        DATETIME2 (7)   NULL,
    CONSTRAINT [PK_ERAClaim] PRIMARY KEY CLUSTERED ([ERAClaimId] ASC),
    CONSTRAINT [FK_ERAClaim_PaymentDetails_PaymentId] FOREIGN KEY ([PaymentId]) REFERENCES [clm].[PaymentDetails] ([PaymentDetailsId])
);






GO
CREATE NONCLUSTERED INDEX [IX_ERAClaim_PaymentId]
    ON [clm].[ERAClaim]([PaymentId] ASC);

