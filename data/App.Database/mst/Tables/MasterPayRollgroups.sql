CREATE TABLE [mst].[MasterPayRollgroups] (
    [PayRollGroupID]        INT            IDENTITY (1, 1) NOT NULL,
    [PayRollGroupName]      VARCHAR (50)   NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_mst_MasterPayRollgroups_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_mst_MasterPayRollgroups_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_mst_MasterPayRollgroups_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_mst_MasterPayRollgroups_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [OrganizationId]        INT            NULL,
    CONSTRAINT [PK_MasterPayRollgroups] PRIMARY KEY CLUSTERED ([PayRollGroupID] ASC)
);



