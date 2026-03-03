CREATE TABLE [org].[OrgMembersDocuments] (
    [OrgMemberDocId]         INT            IDENTITY (1, 1) NOT NULL,
    [OrgMemberUserId]        INT            NOT NULL,
    [DocumentTypeId]         INT            NULL,
    [DocumentTypeName]       VARCHAR (50)   NULL,
    [DocumentExpirationDate] DATETIME2 (7)  NULL,
    [DocumentTitle]          VARCHAR (50)   NOT NULL,
    [DocumentFrontImageUrl]  VARCHAR (500)  NULL,
    [CreatedBy]              INT            CONSTRAINT [df_org_OrgMembersDocuments_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]              DATETIME2 (7)  CONSTRAINT [df_org_OrgMembersDocuments_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]       NVARCHAR (MAX) NULL,
    [LastModifiedBy]         INT            NULL,
    [LastModifiedOn]         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]  NVARCHAR (MAX) NULL,
    [IsActive]               BIT            CONSTRAINT [df_org_OrgMembersDocuments_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]              BIT            CONSTRAINT [df_org_OrgMembersDocuments_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]              INT            NULL,
    [DeletedOn]              DATETIME2 (7)  NULL,
    [DeletedIpAddress]       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_OrgMembersDocuments] PRIMARY KEY CLUSTERED ([OrgMemberDocId] ASC)
);

