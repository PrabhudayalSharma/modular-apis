CREATE TABLE [dbo].[AuditLogTable] (
    [AuditLogTableId]       INT            IDENTITY (1, 1) NOT NULL,
    [TableName]             VARCHAR (100)  NULL,
    [IsActive]              BIT            CONSTRAINT [df_dbo_AuditLogTable_IsActive] DEFAULT ((1)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_dbo_AuditLogTable_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [OrganizationID]        INT            NULL,
    [CreatedBy]             INT            CONSTRAINT [df_dbo_AuditLogTable_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [DeletedBy]             INT            NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_dbo_AuditLogTable_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    CONSTRAINT [PK_AuditLogTable] PRIMARY KEY CLUSTERED ([AuditLogTableId] ASC)
);





