CREATE TABLE [org].[Permissions] (
    [PermissionId]          INT            IDENTITY (1, 1) NOT NULL,
    [OrganizationId]        INT            NOT NULL,
    [RoleId]                INT            NOT NULL,
    [ModuleId]              INT            NULL,
    [ScreenId]              INT            NULL,
    [ActionId]              INT            NULL,
    [Permission]            BIT            NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_org_Permissions_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_org_Permissions_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_org_Permissions_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_org_Permissions_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [IsModuleAccess]        BIT            DEFAULT (NULL) NULL,
    [IsScreenAccess]        BIT            DEFAULT (NULL) NULL,
    CONSTRAINT [PK_Permissions] PRIMARY KEY CLUSTERED ([PermissionId] ASC)
);







