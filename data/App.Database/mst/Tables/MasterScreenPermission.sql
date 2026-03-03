CREATE TABLE [mst].[MasterScreenPermission] (
    [ScreenId]              INT            IDENTITY (1, 1) NOT NULL,
    [ModuleId]              INT            NOT NULL,
    [RoleId]                INT            NOT NULL,
    [ScreenName]            VARCHAR (50)   NOT NULL,
    [ScreenIcon]            VARCHAR (50)   NOT NULL,
    [DisplayOrder]          INT            NOT NULL,
    [NavigationLink]        VARCHAR (50)   NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_mst_MasterScreenPermission_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_mst_MasterScreenPermission_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_mst_MasterScreenPermission_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_mst_MasterScreenPermission_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [OrganizationId]        INT            NULL,
    CONSTRAINT [PK_MasterScreenPermission] PRIMARY KEY CLUSTERED ([ScreenId] ASC)
);



