CREATE TABLE [mst].[MasterPronouns] (
    [PronounsId]            INT            IDENTITY (1, 1) NOT NULL,
    [PronounsName]          VARCHAR (50)   NULL,
    [CreatedBy]             INT            CONSTRAINT [df_mst_MasterPronouns_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_mst_MasterPronouns_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_mst_MasterPronouns_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_mst_MasterPronouns_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [OrganizationId]        INT            NULL,
    CONSTRAINT [PK_MasterPronouns] PRIMARY KEY CLUSTERED ([PronounsId] ASC)
);



