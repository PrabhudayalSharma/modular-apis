CREATE TABLE [mst].[MasterLanguage] (
    [LanguageId]            INT            IDENTITY (1, 1) NOT NULL,
    [LanguageName]          VARCHAR (50)   NULL,
    [CreatedBy]             INT            CONSTRAINT [df_mst_MasterLanguage_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_mst_MasterLanguage_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_mst_MasterLanguage_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_mst_MasterLanguage_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [OrganizationId]        INT            NULL,
    CONSTRAINT [PK_MasterLanguage] PRIMARY KEY CLUSTERED ([LanguageId] ASC)
);



