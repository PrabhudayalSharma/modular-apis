CREATE TABLE [dbo].[MessageDocuments] (
    [Id]                    INT            IDENTITY (1, 1) NOT NULL,
    [MessageID]             INT            NOT NULL,
    [Name]                  VARCHAR (200)  NOT NULL,
    [DocUrl]                VARCHAR (500)  NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_dbo_MessageDocuments_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_dbo_MessageDocuments_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_dbo_MessageDocuments_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_dbo_MessageDocuments_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_MessageDocuments] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_MessageDocuments_Message_MessageID] FOREIGN KEY ([MessageID]) REFERENCES [dbo].[Message] ([Id]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_MessageDocuments_MessageID]
    ON [dbo].[MessageDocuments]([MessageID] ASC);

