CREATE TABLE [dbo].[AuditLogColumn] (
    [AuditLogColumnId]      INT            IDENTITY (1, 1) NOT NULL,
    [ColumnName]            VARCHAR (100)  NULL,
    [IsActive]              BIT            CONSTRAINT [df_dbo_AuditLogColumn_IsActive] DEFAULT ((1)) NOT NULL,
    [AuditLogTableId]       INT            NOT NULL,
    [Query]                 VARCHAR (2000) NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_dbo_AuditLogColumn_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_dbo_AuditLogColumn_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [DeletedBy]             INT            NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_dbo_AuditLogColumn_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    CONSTRAINT [PK_AuditLogColumn] PRIMARY KEY CLUSTERED ([AuditLogColumnId] ASC),
    CONSTRAINT [FK_AuditLogColumn_AuditLogTable_AuditLogTableId] FOREIGN KEY ([AuditLogTableId]) REFERENCES [dbo].[AuditLogTable] ([AuditLogTableId]) ON DELETE CASCADE
);





