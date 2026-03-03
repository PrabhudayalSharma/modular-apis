CREATE TABLE [org].[OrgThirdPartyConfiguration] (
    [ThirdPartyConfigurationId] INT            IDENTITY (1, 1) NOT NULL,
    [ThirdPartyKey]             NVARCHAR (200) NULL,
    [Key]                       NVARCHAR (200) NULL,
    [value]                     NVARCHAR (MAX) NULL,
    [CreatedBy]                 INT            CONSTRAINT [df_org_OrgThirdPartyConfiguration_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                 DATETIME2 (7)  CONSTRAINT [df_org_OrgThirdPartyConfiguration_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]          NVARCHAR (MAX) NULL,
    [LastModifiedBy]            INT            NULL,
    [LastModifiedOn]            DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]     NVARCHAR (MAX) NULL,
    [IsActive]                  BIT            CONSTRAINT [df_org_OrgThirdPartyConfiguration_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                 BIT            CONSTRAINT [df_org_OrgThirdPartyConfiguration_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                 INT            NULL,
    [DeletedOn]                 DATETIME2 (7)  NULL,
    [DeletedIpAddress]          NVARCHAR (MAX) NULL,
    [OrganizationId]            INT            NULL,
    PRIMARY KEY CLUSTERED ([ThirdPartyConfigurationId] ASC)
);

