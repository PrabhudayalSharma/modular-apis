CREATE TABLE [pat].[ClientTreatmentDocumentDetails] (
    [ClientTreatmentDocId]        INT            NOT NULL,
    [ClientTreatmentDocDetailsId] INT            IDENTITY (1, 1) NOT NULL,
    [DocumentName]                VARCHAR (50)   NOT NULL,
    [DocumentURL]                 VARCHAR (200)  NOT NULL,
    [CreatedBy]                   INT            CONSTRAINT [df_org_ClientTreatmentDocumentDetails_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                   DATETIME2 (7)  CONSTRAINT [df_org_ClientTreatmentDocumentDetails_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]            NVARCHAR (MAX) NULL,
    [LastModifiedBy]              INT            NULL,
    [LastModifiedOn]              DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]       NVARCHAR (MAX) NULL,
    [IsActive]                    BIT            CONSTRAINT [df_org_ClientTreatmentDocumentDetails_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                   BIT            CONSTRAINT [df_org_ClientTreatmentDocumentDetails_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                   INT            NULL,
    [DeletedOn]                   DATETIME2 (7)  NULL,
    [DeletedIpAddress]            NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ClientTreatmentDocumentDetails] PRIMARY KEY CLUSTERED ([ClientTreatmentDocDetailsId] ASC),
    CONSTRAINT [FK_ClientTreatmentDocumentDetails_ClientTreatmentDocument_ClientTreatmentDocId] FOREIGN KEY ([ClientTreatmentDocId]) REFERENCES [pat].[ClientTreatmentDocument] ([ClientDocId]) ON DELETE CASCADE
);




GO
CREATE NONCLUSTERED INDEX [IX_ClientTreatmentDocumentDetails_ClientTreatmentDocId]
    ON [pat].[ClientTreatmentDocumentDetails]([ClientTreatmentDocId] ASC);

