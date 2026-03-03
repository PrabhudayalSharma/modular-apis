CREATE TABLE [dbo].[SitePreference] (
    [PreferenceId]          INT            IDENTITY (1, 1) NOT NULL,
    [SiteKey]               NVARCHAR (MAX) NOT NULL,
    [Key]                   NVARCHAR (MAX) NOT NULL,
    [Value]                 NVARCHAR (MAX) NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_dbo_SitePreference_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_dbo_SitePreference_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_dbo_SitePreference_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_dbo_SitePreference_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [OrganizationId]        INT            NULL,
    CONSTRAINT [PK_SitePreference] PRIMARY KEY CLUSTERED ([PreferenceId] ASC)
);

