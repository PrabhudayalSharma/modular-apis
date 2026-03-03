CREATE TABLE [dbo].[MasterFAQs] (
    [MasterFAQId]           INT            IDENTITY (1, 1) NOT NULL,
    [Question]              VARCHAR (2000) NULL,
    [Answer]                VARCHAR (MAX)  NULL,
    [CreatedBy]             INT            CONSTRAINT [df_dbo_MasterFAQs_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_dbo_MasterFAQs_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_dbo_MasterFAQs_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_dbo_MasterFAQs_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_MasterFAQs] PRIMARY KEY CLUSTERED ([MasterFAQId] ASC)
);

