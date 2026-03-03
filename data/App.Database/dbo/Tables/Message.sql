CREATE TABLE [dbo].[Message] (
    [Id]                    INT             IDENTITY (1, 1) NOT NULL,
    [MessageDate]           DATETIME2 (7)   NOT NULL,
    [Subject]               NVARCHAR (1500) NOT NULL,
    [Text]                  NVARCHAR (MAX)  NOT NULL,
    [FromUserID]            INT             NOT NULL,
    [FromUserType]          INT             NOT NULL,
    [UserType]              INT             NOT NULL,
    [IsFavourite]           BIT             DEFAULT (CONVERT([bit],(0))) NOT NULL,
    [OrganizationId]        INT             NOT NULL,
    [ParentMessageId]       INT             NULL,
    [MessageID1]            INT             NULL,
    [CreatedBy]             INT             CONSTRAINT [df_dbo_Message_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)   CONSTRAINT [df_dbo_Message_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX)  NULL,
    [LastModifiedBy]        INT             NULL,
    [LastModifiedOn]        DATETIME2 (7)   NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX)  NULL,
    [IsDeleted]             BIT             CONSTRAINT [df_dbo_Message_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT             NULL,
    [DeletedOn]             DATETIME2 (7)   NULL,
    [DeletedIpAddress]      NVARCHAR (MAX)  NULL,
    [IsActive]              BIT             CONSTRAINT [df_dbo_Message_IsActive] DEFAULT ((1)) NOT NULL,
    [Guid]                  NVARCHAR (100)  NULL,
    CONSTRAINT [PK_Message] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Message_Message_MessageID1] FOREIGN KEY ([MessageID1]) REFERENCES [dbo].[Message] ([Id])
);










GO
CREATE NONCLUSTERED INDEX [IX_Message_MessageID1]
    ON [dbo].[Message]([MessageID1] ASC);

