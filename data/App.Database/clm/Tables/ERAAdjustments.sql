CREATE TABLE [clm].[ERAAdjustments] (
    [ERAAdjustmentId]       INT             IDENTITY (1, 1) NOT NULL,
    [Amount]                DECIMAL (18, 2) NULL,
    [Group]                 NVARCHAR (MAX)  NULL,
    [Code]                  NVARCHAR (MAX)  NULL,
    [ChargeId]              INT             NULL,
    [CreatedBy]             INT             CONSTRAINT [df_clm_ERAAdjustments_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX)  NULL,
    [CreatedOn]             DATETIME2 (7)   CONSTRAINT [df_clm_ERAAdjustments_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [DeletedBy]             INT             NULL,
    [DeletedIpAddress]      NVARCHAR (MAX)  NULL,
    [DeletedOn]             DATETIME2 (7)   NULL,
    [IsActive]              BIT             CONSTRAINT [df_clm_ERAAdjustments_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT             CONSTRAINT [df_clm_ERAAdjustments_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]        INT             NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX)  NULL,
    [LastModifiedOn]        DATETIME2 (7)   NULL,
    CONSTRAINT [PK_ERAAdjustments] PRIMARY KEY CLUSTERED ([ERAAdjustmentId] ASC),
    CONSTRAINT [FK_ERAAdjustments_ERACharge_ChargeId] FOREIGN KEY ([ChargeId]) REFERENCES [clm].[ERACharge] ([ERAChargeId])
);






GO
CREATE NONCLUSTERED INDEX [IX_ERAAdjustments_ChargeId]
    ON [clm].[ERAAdjustments]([ChargeId] ASC);

