CREATE TABLE [clm].[PaymentDetails] (
    [PaymentDetailsId]      INT             IDENTITY (1, 1) NOT NULL,
    [PaidDate]              DATETIME2 (7)   NOT NULL,
    [PayerState]            NVARCHAR (MAX)  NULL,
    [PayerCompanyId]        NVARCHAR (MAX)  NULL,
    [PayerAddr1]            NVARCHAR (MAX)  NULL,
    [ProvRouting]           NVARCHAR (MAX)  NULL,
    [PayerRouting]          NVARCHAR (MAX)  NULL,
    [PayerCity]             NVARCHAR (MAX)  NULL,
    [EraId]                 NVARCHAR (MAX)  NULL,
    [PaymentFormat]         NVARCHAR (MAX)  NULL,
    [PayerName]             NVARCHAR (MAX)  NULL,
    [PaidAmount]            DECIMAL (18, 2) NULL,
    [ProvAccount]           NVARCHAR (MAX)  NULL,
    [PayerAccount]          NVARCHAR (MAX)  NULL,
    [PaymentMethod]         NVARCHAR (MAX)  NULL,
    [PayerZip]              NVARCHAR (MAX)  NULL,
    [CheckNumber]           NVARCHAR (MAX)  NULL,
    [CreatedBy]             INT             CONSTRAINT [df_clm_PaymentDetails_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX)  NULL,
    [CreatedOn]             DATETIME2 (7)   CONSTRAINT [df_clm_PaymentDetails_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [DeletedBy]             INT             NULL,
    [DeletedIpAddress]      NVARCHAR (MAX)  NULL,
    [DeletedOn]             DATETIME2 (7)   NULL,
    [IsActive]              BIT             CONSTRAINT [df_clm_PaymentDetails_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT             CONSTRAINT [df_clm_PaymentDetails_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]        INT             NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX)  NULL,
    [LastModifiedOn]        DATETIME2 (7)   NULL,
    CONSTRAINT [PK_PaymentDetails] PRIMARY KEY CLUSTERED ([PaymentDetailsId] ASC)
);



