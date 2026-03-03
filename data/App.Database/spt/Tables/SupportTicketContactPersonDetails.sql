CREATE TABLE [spt].[SupportTicketContactPersonDetails] (
    [SupportTicketContactPersonDetailsId] INT            IDENTITY (1, 1) NOT NULL,
    [SupportTicketId]                     INT            NOT NULL,
    [ContactPersonName]                   NVARCHAR (MAX) NOT NULL,
    [ContactPersonEmail]                  NVARCHAR (MAX) NOT NULL,
    [ContactPersonPhone]                  NVARCHAR (MAX) NOT NULL,
    [CreatedBy]                           INT            CONSTRAINT [df_spt_SupportTicketContactPersonDetails_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                           DATETIME2 (7)  CONSTRAINT [df_spt_SupportTicketContactPersonDetails_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]                    NVARCHAR (MAX) NULL,
    [LastModifiedBy]                      INT            NULL,
    [LastModifiedOn]                      DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]               NVARCHAR (MAX) NULL,
    [IsActive]                            BIT            CONSTRAINT [df_spt_SupportTicketContactPersonDetails_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                           BIT            CONSTRAINT [df_spt_SupportTicketContactPersonDetails_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                           INT            NULL,
    [DeletedOn]                           DATETIME2 (7)  NULL,
    [DeletedIpAddress]                    NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_SupportTicketContactPersonDetails] PRIMARY KEY CLUSTERED ([SupportTicketContactPersonDetailsId] ASC)
);



