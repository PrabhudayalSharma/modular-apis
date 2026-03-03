CREATE TABLE [org].[UpdateHistory] (
    [Id]                    INT            IDENTITY (1, 1) NOT NULL,
    [TablePkId]             INT            NULL,
    [TableName]             NVARCHAR (MAX) NULL,
    [ColumnName]            NVARCHAR (MAX) NULL,
    [OldValue]              NVARCHAR (MAX) NULL,
    [NewValue]              NVARCHAR (MAX) NULL,
    [Remarks]               NVARCHAR (MAX) NULL,
    [HistBatchId]           NVARCHAR (MAX) NULL,
    [CreatedBy]             INT            CONSTRAINT [df_org_UpdateHistory_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_org_UpdateHistory_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [DeletedBy]             INT            NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [IsActive]              BIT            CONSTRAINT [df_org_UpdateHistory_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_org_UpdateHistory_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    CONSTRAINT [PK_UpdateHistory] PRIMARY KEY CLUSTERED ([Id] ASC)
);



