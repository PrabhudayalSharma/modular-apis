CREATE TABLE [pat].[ClientMailingAddress] (
    [ClientMailingAddressId] INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]               INT            NOT NULL,
    [MailingAddress]         VARCHAR (500)  NULL,
    [MailingAptOrUnit]       VARCHAR (500)  NULL,
    [MailingCityName]        VARCHAR (500)  NULL,
    [MailingStateId]         INT            NULL,
    [MailingZipCode]         VARCHAR (500)  NULL,
    [CreatedBy]              INT            CONSTRAINT [df_org_ClientMailingAddress_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]              DATETIME2 (7)  CONSTRAINT [df_org_ClientMailingAddress_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]       NVARCHAR (MAX) NULL,
    [LastModifiedBy]         INT            NULL,
    [LastModifiedOn]         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]  NVARCHAR (MAX) NULL,
    [IsActive]               BIT            CONSTRAINT [df_org_ClientMailingAddress_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]              BIT            CONSTRAINT [df_org_ClientMailingAddress_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]              INT            NULL,
    [DeletedOn]              DATETIME2 (7)  NULL,
    [DeletedIpAddress]       NVARCHAR (MAX) NULL,
    [SameAsPrimaryAddress]   BIT            NULL,
    [VersionId]              INT            NULL,
    [Guid]                   NVARCHAR (100) NULL,
    CONSTRAINT [PK_ClientMailingAddress] PRIMARY KEY CLUSTERED ([ClientMailingAddressId] ASC),
    CONSTRAINT [FK_ClientMailingAddress_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_ClientMailingAddress_ClientId]
    ON [pat].[ClientMailingAddress]([ClientId] ASC);

