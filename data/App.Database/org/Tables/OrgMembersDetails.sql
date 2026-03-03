CREATE TABLE [org].[OrgMembersDetails] (
    [OrgMembersDetailsId]       INT            IDENTITY (1, 1) NOT NULL,
    [OrgMemberUserId]           INT            NOT NULL,
    [OrganizationId]            INT            NOT NULL,
    [FirstName]                 VARCHAR (50)   NOT NULL,
    [MiddleName]                VARCHAR (50)   NULL,
    [LastName]                  VARCHAR (50)   NOT NULL,
    [Address]                   VARCHAR (100)  NULL,
    [CountryId]                 INT            NULL,
    [Unit]                      VARCHAR (30)   NULL,
    [CityName]                  VARCHAR (50)   NULL,
    [StateId]                   INT            NULL,
    [ZipCode]                   VARCHAR (20)   NULL,
    [DegreeId]                  INT            NULL,
    [PractitionerLicenseNumber] VARCHAR (50)   NULL,
    [NPI]                       VARCHAR (50)   NULL,
    [DateOfBirth]               DATETIME2 (7)  NULL,
    [DateOfHire]                DATETIME2 (7)  NULL,
    [RoleId]                    INT            NULL,
    [Email]                     VARCHAR (50)   NOT NULL,
    [GenderId]                  INT            NULL,
    [CHAQID]                    VARCHAR (50)   NULL,
    [PhoneNo]                   VARCHAR (20)   NULL,
    [TaxId]                     NVARCHAR (50)  NULL,
    [PayrollGroupId]            INT            NULL,
    [AssessmentFromRate]        FLOAT (53)     NULL,
    [TreatmentNotesRate]        FLOAT (53)     NULL,
    [LocationId]                INT            NULL,
    [ImageUrl]                  VARCHAR (200)  NULL,
    [IsPortalAccess]            BIT            NOT NULL,
    [LaunguageId]               INT            NULL,
    [CreatedBy]                 INT            CONSTRAINT [df_org_OrgMembersDetails_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                 DATETIME2 (7)  CONSTRAINT [df_org_OrgMembersDetails_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]          NVARCHAR (MAX) NULL,
    [LastModifiedBy]            INT            NULL,
    [LastModifiedOn]            DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]     NVARCHAR (MAX) NULL,
    [IsActive]                  BIT            CONSTRAINT [df_org_OrgMembersDetails_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                 BIT            CONSTRAINT [df_org_OrgMembersDetails_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                 INT            NULL,
    [DeletedOn]                 DATETIME2 (7)  NULL,
    [DeletedIpAddress]          NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_OrgMembersDetails] PRIMARY KEY CLUSTERED ([OrgMembersDetailsId] ASC),
    CONSTRAINT [FK_OrgMembersDetails_OrgMemberUser_OrgMemberUserId] FOREIGN KEY ([OrgMemberUserId]) REFERENCES [org].[OrgMemberUser] ([OrgMemberUserId]) ON DELETE CASCADE
);




GO
CREATE NONCLUSTERED INDEX [IX_OrgMembersDetails_OrgMemberUserId]
    ON [org].[OrgMembersDetails]([OrgMemberUserId] ASC);

