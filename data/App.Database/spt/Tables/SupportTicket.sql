CREATE TABLE [spt].[SupportTicket] (
    [SupportTicketId]       INT            IDENTITY (1, 1) NOT NULL,
    [OrganizationId]        INT            NULL,
    [TicketNumber]          NVARCHAR (20)  NULL,
    [Subject]               NVARCHAR (200) NOT NULL,
    [CategoryId]            INT            NULL,
    [PriorityId]            INT            NULL,
    [StatusId]              INT            NULL,
    [TypeId]                INT            NULL,
    [IsRead]                BIT            NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_spt_SupportTicket_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_spt_SupportTicket_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_spt_SupportTicket_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_spt_SupportTicket_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [CloseDate]             DATETIME2 (7)  NULL,
    [Comment]               NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [ContactPersonName]     NVARCHAR (MAX) NULL,
    [ContactPersonEmail]    NVARCHAR (MAX) NULL,
    [ContactPersonPhone]    NVARCHAR (MAX) NULL,
    [IsSuperAdmin]          INT            NULL,
    CONSTRAINT [PK_SupportTicket] PRIMARY KEY CLUSTERED ([SupportTicketId] ASC)
);





