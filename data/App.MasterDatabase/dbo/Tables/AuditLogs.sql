CREATE TABLE [dbo].[AuditLogs] (
    [AuditLogsId]                 INT            IDENTITY (1, 1) NOT NULL,
    [OldValue]                    VARCHAR (MAX)  NULL,
    [NewValue]                    VARCHAR (MAX)  NULL,
    [Action]                      VARCHAR (20)   NULL,
    [AuditLogColumnId]            INT            NULL,
    [ClientId]                    INT            NULL,
    [CreatedBy]                   INT            CONSTRAINT [df_dbo_AuditLogs_CreatedBy] DEFAULT ((0)) NOT NULL,
    [userType]                    INT            NULL,
    [CreatedOn]                   DATETIME2 (7)  CONSTRAINT [df_dbo_AuditLogs_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [ScreenName]                  VARCHAR (200)  NULL,
    [EncryptionCode]              VARCHAR (MAX)  NULL,
    [AccessedToDelete]            BIT            NULL,
    [ParentInfo]                  VARCHAR (200)  NULL,
    [IPAddress]                   VARCHAR (200)  NULL,
    [OrganizationID]              INT            NULL,
    [LoginAttempt]                VARCHAR (100)  NULL,
    [OrganizationsOrganizationId] INT            NULL,
    [CreatedIpAddress]            NVARCHAR (MAX) NULL,
    [DeletedBy]                   INT            NULL,
    [DeletedIpAddress]            NVARCHAR (MAX) NULL,
    [DeletedOn]                   DATETIME2 (7)  NULL,
    [IsActive]                    BIT            CONSTRAINT [df_dbo_AuditLogs_IsActive] DEFAULT ((1)) NULL,
    [IsDeleted]                   BIT            CONSTRAINT [df_dbo_AuditLogs_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]              INT            NULL,
    [LastModifiedIpAddress]       NVARCHAR (MAX) NULL,
    [LastModifiedOn]              DATETIME2 (7)  NULL,
    [TablePkId]                   INT            NULL,
    CONSTRAINT [PK_AuditLogs] PRIMARY KEY CLUSTERED ([AuditLogsId] ASC),
    CONSTRAINT [FK_AuditLogs_AuditLogColumn_AuditLogColumnId] FOREIGN KEY ([AuditLogColumnId]) REFERENCES [dbo].[AuditLogColumn] ([AuditLogColumnId]),
    CONSTRAINT [FK_AuditLogs_Organizations_OrganizationId] FOREIGN KEY ([OrganizationsOrganizationId]) REFERENCES [dbo].[Organizations] ([OrganizationId])
);







