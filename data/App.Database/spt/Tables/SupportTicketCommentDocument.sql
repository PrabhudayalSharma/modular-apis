CREATE TABLE [spt].[SupportTicketCommentDocument] (
    [SupportTicketCommentDocumentId] INT            IDENTITY (1, 1) NOT NULL,
    [SupportTicketId]                INT            NULL,
    [SupportTicketCommentsId]        INT            NULL,
    [DocumentName]                   NVARCHAR (MAX) NOT NULL,
    [TicketCommentDocumentUrl]       NVARCHAR (MAX) NOT NULL,
    [CreatedBy]                      INT            CONSTRAINT [df_spt_SupportTicketCommentDocument_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                      DATETIME2 (7)  CONSTRAINT [df_spt_SupportTicketCommentDocument_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]               NVARCHAR (MAX) NULL,
    [LastModifiedBy]                 INT            NULL,
    [LastModifiedOn]                 DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]          NVARCHAR (MAX) NULL,
    [IsActive]                       BIT            CONSTRAINT [df_spt_SupportTicketCommentDocument_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                      BIT            CONSTRAINT [df_spt_SupportTicketCommentDocument_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                      INT            NULL,
    [DeletedOn]                      DATETIME2 (7)  NULL,
    [DeletedIpAddress]               NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_SupportTicketCommentDocument] PRIMARY KEY CLUSTERED ([SupportTicketCommentDocumentId] ASC)
);



