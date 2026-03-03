CREATE TABLE [mst].[MasterModuleType] (
    [ModuleId]              INT            IDENTITY (1, 1) NOT NULL,
    [ModuleName]            VARCHAR (50)   NOT NULL,
    [RoleId]                INT            NOT NULL,
    [DisplayOrder]          INT            NOT NULL,
    [ModuleIcon]            NVARCHAR (MAX) NOT NULL,
    [NavigationLink]        VARCHAR (50)   NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_mst_MasterModuleType_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_mst_MasterModuleType_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_mst_MasterModuleType_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_mst_MasterModuleType_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [OrganizationId]        INT            NULL,
    [isMenu]                BIT            DEFAULT ((0)) NULL,
    CONSTRAINT [PK_MasterModuleType] PRIMARY KEY CLUSTERED ([ModuleId] ASC)
);



