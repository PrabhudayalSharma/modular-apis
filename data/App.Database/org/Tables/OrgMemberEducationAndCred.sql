CREATE TABLE [org].[OrgMemberEducationAndCred] (
    [OrgMemberEducationAndCredId] INT            IDENTITY (1, 1) NOT NULL,
    [OrgMemberId]                 INT            NOT NULL,
    [Degree]                      VARCHAR (50)   NOT NULL,
    [Credentials]                 VARCHAR (50)   NOT NULL,
    [CAQHid]                      VARCHAR (50)   NOT NULL,
    [NPI]                         VARCHAR (50)   NOT NULL,
    [StateLicense]                VARCHAR (50)   NOT NULL,
    [SLExpirationDate]            DATETIME2 (7)  NULL,
    [DEA]                         VARCHAR (50)   NOT NULL,
    [DEAExpirationDate]           DATETIME2 (7)  NULL,
    [CDS]                         VARCHAR (50)   NOT NULL,
    [CDSEXpirationDate]           DATETIME2 (7)  NULL,
    [BoardAffiliationName]        VARCHAR (50)   NOT NULL,
    [BoardID]                     VARCHAR (50)   NOT NULL,
    [BoardExpirationDate]         DATETIME2 (7)  NULL,
    [CreatedBy]                   INT            CONSTRAINT [df_org_OrgMemberEducationAndCred_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                   DATETIME2 (7)  CONSTRAINT [df_org_OrgMemberEducationAndCred_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]            NVARCHAR (MAX) NULL,
    [LastModifiedBy]              INT            NULL,
    [LastModifiedOn]              DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]       NVARCHAR (MAX) NULL,
    [IsActive]                    BIT            CONSTRAINT [df_org_OrgMemberEducationAndCred_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                   BIT            CONSTRAINT [df_org_OrgMemberEducationAndCred_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                   INT            NULL,
    [DeletedOn]                   DATETIME2 (7)  NULL,
    [DeletedIpAddress]            NVARCHAR (MAX) NULL,
    [BoardAffiliationName2]       VARCHAR (50)   NULL,
    [BoardExpirationDate2]        DATETIME2 (7)  NULL,
    [BoardID2]                    VARCHAR (50)   NULL,
    [SLExpirationDate2]           DATETIME2 (7)  NULL,
    [StateLicense2]               VARCHAR (50)   NULL,
    [StateLicenseStateId]         INT            NULL,
    [StateLicenseStateId2]        INT            NULL,
    CONSTRAINT [PK_OrgMemberEducationAndCred] PRIMARY KEY CLUSTERED ([OrgMemberEducationAndCredId] ASC),
    CONSTRAINT [FK_OrgMemberEducationAndCred_OrgMemberInfo_OrgMemberId] FOREIGN KEY ([OrgMemberId]) REFERENCES [org].[OrgMemberInfo] ([OrgMemberId]) ON DELETE CASCADE
);




GO
CREATE NONCLUSTERED INDEX [IX_OrgMemberEducationAndCred_OrgMemberId]
    ON [org].[OrgMemberEducationAndCred]([OrgMemberId] ASC);

