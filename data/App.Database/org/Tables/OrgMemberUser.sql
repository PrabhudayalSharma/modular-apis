CREATE TABLE [org].[OrgMemberUser] (
    [OrgMemberUserId]       INT            IDENTITY (1, 1) NOT NULL,
    [UserName]              VARCHAR (100)  NOT NULL,
    [Password]              VARCHAR (100)  NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_org_OrgMemberUser_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_org_OrgMemberUser_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_org_OrgMemberUser_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_org_OrgMemberUser_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_OrgMemberUser] PRIMARY KEY CLUSTERED ([OrgMemberUserId] ASC)
);

