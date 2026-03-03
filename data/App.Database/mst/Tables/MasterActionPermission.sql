CREATE TABLE [mst].[MasterActionPermission] (
    [ActionId]              INT            IDENTITY (1, 1) NOT NULL,
    [ModuleId]              INT            NULL,
    [RoleId]                INT            NOT NULL,
    [ScreenId]              INT            NULL,
    [ActionName]            VARCHAR (50)   NOT NULL,
    [DisplayOrder]          INT            NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_mst_MasterActionPermission_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_mst_MasterActionPermission_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_mst_MasterActionPermission_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_mst_MasterActionPermission_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [OrganizationId]        INT            NULL,
    CONSTRAINT [PK_MasterActionPermission] PRIMARY KEY CLUSTERED ([ActionId] ASC)
);



