CREATE TABLE [mst].[MasterReferalSource] (
    [ReferalSourceID]       INT            IDENTITY (1, 1) NOT NULL,
    [ReferalSourceName]     VARCHAR (50)   NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_mst_MasterReferalSource_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_mst_MasterReferalSource_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_mst_MasterReferalSource_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_mst_MasterReferalSource_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [OrganizationId]        INT            NULL,
    CONSTRAINT [PK_MasterReferalSource] PRIMARY KEY CLUSTERED ([ReferalSourceID] ASC)
);



