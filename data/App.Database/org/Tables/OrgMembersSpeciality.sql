CREATE TABLE [org].[OrgMembersSpeciality] (
    [OrgMembersSpecialityId] INT            IDENTITY (1, 1) NOT NULL,
    [OrgMemberUserId]        INT            NOT NULL,
    [SpecialityID]           INT            NOT NULL,
    [CreatedBy]              INT            CONSTRAINT [df_org_OrgMembersSpeciality_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]              DATETIME2 (7)  CONSTRAINT [df_org_OrgMembersSpeciality_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]       NVARCHAR (MAX) NULL,
    [LastModifiedBy]         INT            NULL,
    [LastModifiedOn]         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]  NVARCHAR (MAX) NULL,
    [IsActive]               BIT            CONSTRAINT [df_org_OrgMembersSpeciality_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]              BIT            CONSTRAINT [df_org_OrgMembersSpeciality_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]              INT            NULL,
    [DeletedOn]              DATETIME2 (7)  NULL,
    [DeletedIpAddress]       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_OrgMembersSpeciality] PRIMARY KEY CLUSTERED ([OrgMembersSpecialityId] ASC)
);

