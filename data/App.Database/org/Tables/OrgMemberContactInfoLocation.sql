CREATE TABLE [org].[OrgMemberContactInfoLocation] (
    [LocationId]            INT            IDENTITY (1, 1) NOT NULL,
    [OrgMemberId]           INT            NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_org_OrgMemberContactInfoLocation_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_org_OrgMemberContactInfoLocation_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_org_OrgMemberContactInfoLocation_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_org_OrgMemberContactInfoLocation_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [Location]              INT            DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_OrgMemberContactInfoLocation] PRIMARY KEY CLUSTERED ([LocationId] ASC),
    CONSTRAINT [FK_OrgMemberContactInfoLocation_OrgMemberInfo_OrgMemberId] FOREIGN KEY ([OrgMemberId]) REFERENCES [org].[OrgMemberInfo] ([OrgMemberId]) ON DELETE CASCADE
);




GO
CREATE NONCLUSTERED INDEX [IX_OrgMemberContactInfoLocation_OrgMemberId]
    ON [org].[OrgMemberContactInfoLocation]([OrgMemberId] ASC);

