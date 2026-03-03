CREATE TABLE [pat].[ClientDocuments] (
    [ClientDocId]            INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]               INT            NOT NULL,
    [DocumentTypeId]         INT            NULL,
    [DocumentExpirationDate] DATETIME2 (7)  NULL,
    [DocumentTitle]          VARCHAR (100)  NOT NULL,
    [DocumentFrontImageUrl]  VARCHAR (MAX)  NOT NULL,
    [CreatedBy]              INT            CONSTRAINT [df_org_ClientDocuments_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]              DATETIME2 (7)  CONSTRAINT [df_org_ClientDocuments_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]       NVARCHAR (MAX) NULL,
    [LastModifiedBy]         INT            NULL,
    [LastModifiedOn]         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]  NVARCHAR (MAX) NULL,
    [IsActive]               BIT            CONSTRAINT [df_org_ClientDocuments_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]              BIT            CONSTRAINT [df_org_ClientDocuments_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]              INT            NULL,
    [DeletedOn]              DATETIME2 (7)  NULL,
    [DeletedIpAddress]       NVARCHAR (MAX) NULL,
    [OrgMemberUserId]        INT            DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_ClientDocuments] PRIMARY KEY CLUSTERED ([ClientDocId] ASC),
    CONSTRAINT [FK_ClientDocuments_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);




GO
CREATE NONCLUSTERED INDEX [IX_ClientDocuments_ClientId]
    ON [pat].[ClientDocuments]([ClientId] ASC);

