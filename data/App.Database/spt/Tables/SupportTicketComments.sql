CREATE TABLE [spt].[SupportTicketComments] (
    [SupportTicketCommentsId] INT            IDENTITY (1, 1) NOT NULL,
    [SupportTicketId]         INT            NULL,
    [SuperAdminLoginId]       INT            NOT NULL,
    [Content]                 NVARCHAR (MAX) NOT NULL,
    [CreatedBy]               INT            CONSTRAINT [df_spt_SupportTicketComments_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]               DATETIME2 (7)  CONSTRAINT [df_spt_SupportTicketComments_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]        NVARCHAR (MAX) NULL,
    [LastModifiedBy]          INT            NULL,
    [LastModifiedOn]          DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]   NVARCHAR (MAX) NULL,
    [IsActive]                BIT            CONSTRAINT [df_spt_SupportTicketComments_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]               BIT            CONSTRAINT [df_spt_SupportTicketComments_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]               INT            NULL,
    [DeletedOn]               DATETIME2 (7)  NULL,
    [DeletedIpAddress]        NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_SupportTicketComments] PRIMARY KEY CLUSTERED ([SupportTicketCommentsId] ASC)
);



