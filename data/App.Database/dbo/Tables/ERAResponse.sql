CREATE TABLE [dbo].[ERAResponse] (
    [ERAResponseId]         INT            IDENTITY (1, 1) NOT NULL,
    [last_eraid]            INT            NULL,
    [check_number]          NVARCHAR (MAX) NULL,
    [payer_companyid]       NVARCHAR (MAX) NULL,
    [paid_amount]           NVARCHAR (MAX) NULL,
    [payment_format]        NVARCHAR (MAX) NULL,
    [payerid]               NVARCHAR (MAX) NULL,
    [prov_name]             NVARCHAR (MAX) NULL,
    [eraid]                 INT            NULL,
    [prov_account]          NVARCHAR (MAX) NULL,
    [payment_method]        NVARCHAR (MAX) NULL,
    [paid_date]             NVARCHAR (MAX) NULL,
    [payer_name]            NVARCHAR (MAX) NULL,
    [pcn]                   NVARCHAR (MAX) NULL,
    [claim_received_date]   NVARCHAR (MAX) NULL,
    [total_paid]            NVARCHAR (MAX) NULL,
    [TotalCharge]           NVARCHAR (MAX) NULL,
    [CreatedBy]             INT            CONSTRAINT [df_dbo_ERAResponse_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_dbo_ERAResponse_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_dbo_ERAResponse_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_dbo_ERAResponse_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ERAResponse] PRIMARY KEY CLUSTERED ([ERAResponseId] ASC)
);



