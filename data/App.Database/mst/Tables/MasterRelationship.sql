CREATE TABLE [mst].[MasterRelationship] (
    [RelationshipID]        INT            IDENTITY (1, 1) NOT NULL,
    [RelationshipName]      VARCHAR (50)   NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_mst_MasterRelationship_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_mst_MasterRelationship_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_mst_MasterRelationship_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_mst_MasterRelationship_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [RelationshipType]      INT            DEFAULT ((0)) NOT NULL,
    [OrganizationId]        INT            NULL,
    CONSTRAINT [PK_MasterRelationship] PRIMARY KEY CLUSTERED ([RelationshipID] ASC)
);



