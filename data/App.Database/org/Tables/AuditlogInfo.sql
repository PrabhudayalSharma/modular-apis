CREATE TABLE [org].[AuditlogInfo] (
    [AuditLogId]            INT            IDENTITY (1, 1) NOT NULL,
    [OrganizationId]        INT            NOT NULL,
    [Screen]                VARCHAR (100)  NOT NULL,
    [UserName]              VARCHAR (50)   NOT NULL,
    [AccessToken]           VARCHAR (MAX)  NOT NULL,
    [ErrorMessage]          VARCHAR (500)  NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_org_AuditlogInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_org_AuditlogInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_org_AuditlogInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_org_AuditlogInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_AuditlogInfo] PRIMARY KEY CLUSTERED ([AuditLogId] ASC)
);



