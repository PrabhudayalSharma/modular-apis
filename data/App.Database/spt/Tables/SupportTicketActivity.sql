CREATE TABLE [spt].[SupportTicketActivity] (
    [SupportTicketActivityId] INT            IDENTITY (1, 1) NOT NULL,
    [SupportTicketId]         INT            NULL,
    [Content]                 NVARCHAR (MAX) NOT NULL,
    [CreatedBy]               INT            CONSTRAINT [df_spt_SupportTicketActivity_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]               DATETIME2 (7)  CONSTRAINT [df_spt_SupportTicketActivity_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]        NVARCHAR (MAX) NULL,
    [LastModifiedBy]          INT            NULL,
    [LastModifiedOn]          DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]   NVARCHAR (MAX) NULL,
    [IsActive]                BIT            CONSTRAINT [df_spt_SupportTicketActivity_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]               BIT            CONSTRAINT [df_spt_SupportTicketActivity_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]               INT            NULL,
    [DeletedOn]               DATETIME2 (7)  NULL,
    [DeletedIpAddress]        NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_SupportTicketActivity] PRIMARY KEY CLUSTERED ([SupportTicketActivityId] ASC)
);



