CREATE TABLE [pat].[RelationShipHistory] (
    [RelationShipHistoryId] INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]              INT            NOT NULL,
    [MaterialStatus]        VARCHAR (200)  NULL,
    [NumberOfChildren]      NVARCHAR (MAX) NOT NULL,
    [CurrentLiving]         NVARCHAR (MAX) NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_pat_RelationShipHistory_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_pat_RelationShipHistory_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_pat_RelationShipHistory_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_pat_RelationShipHistory_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [ProgressNoteId]        INT            NULL,
    CONSTRAINT [PK_RelationShipHistory] PRIMARY KEY CLUSTERED ([RelationShipHistoryId] ASC),
    CONSTRAINT [FK_RelationShipHistory_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_RelationShipHistory_ClientId]
    ON [pat].[RelationShipHistory]([ClientId] ASC);

