CREATE TABLE [spt].[SupportTicketDocument] (
    [SupportTicketDocumentId] INT            IDENTITY (1, 1) NOT NULL,
    [SupportTicketId]         INT            NULL,
    [DocumentName]            NVARCHAR (MAX) NOT NULL,
    [TicketDocumentUrl]       NVARCHAR (MAX) NOT NULL,
    [CreatedBy]               INT            CONSTRAINT [df_spt_SupportTicketDocument_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]               DATETIME2 (7)  CONSTRAINT [df_spt_SupportTicketDocument_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]        NVARCHAR (MAX) NULL,
    [LastModifiedBy]          INT            NULL,
    [LastModifiedOn]          DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]   NVARCHAR (MAX) NULL,
    [IsActive]                BIT            CONSTRAINT [df_spt_SupportTicketDocument_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]               BIT            CONSTRAINT [df_spt_SupportTicketDocument_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]               INT            NULL,
    [DeletedOn]               DATETIME2 (7)  NULL,
    [DeletedIpAddress]        NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_SupportTicketDocument] PRIMARY KEY CLUSTERED ([SupportTicketDocumentId] ASC)
);



