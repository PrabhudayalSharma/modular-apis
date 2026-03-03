CREATE TABLE [org].[OrgFacilitiesSetupInfo] (
    [OrgFacilitiesSetupId]  INT            IDENTITY (1, 1) NOT NULL,
    [OrganizationId]        INT            NOT NULL,
    [PracticeName]          VARCHAR (50)   NOT NULL,
    [PracticeType]          INT            NULL,
    [TaxId]                 VARCHAR (20)   NOT NULL,
    [NPI2]                  VARCHAR (20)   NOT NULL,
    [CLIAnumber]            VARCHAR (20)   NOT NULL,
    [Website]               VARCHAR (50)   NOT NULL,
    [Phone]                 VARCHAR (20)   NOT NULL,
    [Email]                 VARCHAR (50)   NOT NULL,
    [Fax]                   VARCHAR (100)  NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_org_OrgFacilitiesSetupInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_org_OrgFacilitiesSetupInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_org_OrgFacilitiesSetupInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_org_OrgFacilitiesSetupInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [SecondaryPhone]        VARCHAR (20)   DEFAULT ('') NOT NULL,
    [City]                  VARCHAR (20)   DEFAULT ('') NOT NULL,
    [State]                 VARCHAR (20)   DEFAULT ('') NULL,
    [StreetAddress1]        VARCHAR (100)  DEFAULT ('') NOT NULL,
    [StreetAddress2]        VARCHAR (100)  DEFAULT ('') NOT NULL,
    [ZipCode]               VARCHAR (20)   DEFAULT ('') NOT NULL,
    CONSTRAINT [PK_OrgFacilitiesSetupInfo] PRIMARY KEY CLUSTERED ([OrgFacilitiesSetupId] ASC)
);





