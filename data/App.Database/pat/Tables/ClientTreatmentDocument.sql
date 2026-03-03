CREATE TABLE [pat].[ClientTreatmentDocument] (
    [ClientDocId]            INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]               INT            NOT NULL,
    [OrgMemberUserId]        INT            NOT NULL,
    [DocumentTypeId]         INT            NULL,
    [DocumentExpirationDate] DATETIME2 (7)  NULL,
    [DocumentDescription]    VARCHAR (200)  NOT NULL,
    [CreatedBy]              INT            CONSTRAINT [df_org_ClientTreatmentDocument_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]              DATETIME2 (7)  CONSTRAINT [df_org_ClientTreatmentDocument_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]       NVARCHAR (MAX) NULL,
    [LastModifiedBy]         INT            NULL,
    [LastModifiedOn]         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]  NVARCHAR (MAX) NULL,
    [IsActive]               BIT            CONSTRAINT [df_org_ClientTreatmentDocument_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]              BIT            CONSTRAINT [df_org_ClientTreatmentDocument_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]              INT            NULL,
    [DeletedOn]              DATETIME2 (7)  NULL,
    [DeletedIpAddress]       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ClientTreatmentDocument] PRIMARY KEY CLUSTERED ([ClientDocId] ASC),
    CONSTRAINT [FK_ClientTreatmentDocument_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);




GO
CREATE NONCLUSTERED INDEX [IX_ClientTreatmentDocument_ClientId]
    ON [pat].[ClientTreatmentDocument]([ClientId] ASC);

