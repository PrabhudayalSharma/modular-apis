CREATE TABLE [pat].[ClientAddressContactInfo] (
    [ClientAddressContactInfoId] INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                   INT            NOT NULL,
    [PrimaryAddress]             NVARCHAR (MAX) NOT NULL,
    [AptOrUnit]                  NVARCHAR (MAX) NOT NULL,
    [CityName]                   NVARCHAR (MAX) NOT NULL,
    [StateId]                    INT            NULL,
    [ZipCode]                    NVARCHAR (MAX) NULL,
    [CreatedBy]                  INT            CONSTRAINT [df_org_ClientAddressContactInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                  DATETIME2 (7)  CONSTRAINT [df_org_ClientAddressContactInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]           NVARCHAR (MAX) NULL,
    [LastModifiedBy]             INT            NULL,
    [LastModifiedOn]             DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]      NVARCHAR (MAX) NULL,
    [IsActive]                   BIT            CONSTRAINT [df_org_ClientAddressContactInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                  BIT            CONSTRAINT [df_org_ClientAddressContactInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                  INT            NULL,
    [DeletedOn]                  DATETIME2 (7)  NULL,
    [DeletedIpAddress]           NVARCHAR (MAX) NULL,
    [VersionId]                  INT            NULL,
    [Guid]                       NVARCHAR (100) NULL,
    CONSTRAINT [PK_ClientAddressContactInfo] PRIMARY KEY CLUSTERED ([ClientAddressContactInfoId] ASC),
    CONSTRAINT [FK_ClientAddressContactInfo_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_ClientAddressContactInfo_ClientId]
    ON [pat].[ClientAddressContactInfo]([ClientId] ASC);

