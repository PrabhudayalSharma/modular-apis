CREATE TABLE [org].[OrgFacilitySetupPayToAddress] (
    [PayToAddressId]        INT            IDENTITY (1, 1) NOT NULL,
    [OrgFacilitiesSetupId]  INT            NULL,
    [StreetAddress2]        VARCHAR (100)  NOT NULL,
    [ZipCode]               VARCHAR (20)   NOT NULL,
    [State]                 VARCHAR (20)   NULL,
    [City]                  VARCHAR (20)   NOT NULL,
    [TimeZone]              VARCHAR (100)  NOT NULL,
    [TimeZoneId]            INT            NULL,
    [CreatedBy]             INT            CONSTRAINT [df_org_OrgFacilitySetupPayToAddress_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_org_OrgFacilitySetupPayToAddress_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_org_OrgFacilitySetupPayToAddress_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_org_OrgFacilitySetupPayToAddress_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [StreetAddress1]        VARCHAR (100)  DEFAULT ('') NOT NULL,
    CONSTRAINT [PK_OrgFacilitySetupPayToAddress] PRIMARY KEY CLUSTERED ([PayToAddressId] ASC),
    CONSTRAINT [FK_OrgFacilitySetupPayToAddress_OrgFacilitiesSetupInfo_OrgFacilitiesSetupId] FOREIGN KEY ([OrgFacilitiesSetupId]) REFERENCES [org].[OrgFacilitiesSetupInfo] ([OrgFacilitiesSetupId]) ON DELETE CASCADE
);










GO
CREATE NONCLUSTERED INDEX [IX_OrgFacilitySetupPayToAddress_OrgFacilitiesSetupId]
    ON [org].[OrgFacilitySetupPayToAddress]([OrgFacilitiesSetupId] ASC);

