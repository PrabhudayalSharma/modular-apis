CREATE TABLE [dbo].[MessageRecepient] (
    [Id]                    INT            IDENTITY (1, 1) NOT NULL,
    [MessageDate]           DATETIME2 (7)  NOT NULL,
    [Unread]                BIT            DEFAULT (CONVERT([bit],(1))) NOT NULL,
    [MessageId]             INT            NOT NULL,
    [ToUserID]              INT            NOT NULL,
    [IsFavourite]           BIT            DEFAULT (CONVERT([bit],(0))) NOT NULL,
    [CreatedByUserType]     INT            NOT NULL,
    [ToUserType]            INT            NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_dbo_MessageRecepient_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_dbo_MessageRecepient_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_dbo_MessageRecepient_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_dbo_MessageRecepient_IsActive] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_MessageRecepient] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_MessageRecepient_Message_MessageId] FOREIGN KEY ([MessageId]) REFERENCES [dbo].[Message] ([Id]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_MessageRecepient_MessageId]
    ON [dbo].[MessageRecepient]([MessageId] ASC);

