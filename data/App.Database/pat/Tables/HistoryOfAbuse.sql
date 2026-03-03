CREATE TABLE [pat].[HistoryOfAbuse] (
    [HistoryOfAbuseId]        INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                INT            NOT NULL,
    [PhysicalAbuse]           NVARCHAR (MAX) NOT NULL,
    [EmotionalAbuseWhoRaised] NVARCHAR (MAX) NOT NULL,
    [SexualAbuse]             NVARCHAR (MAX) NOT NULL,
    [OtherAbuse]              NVARCHAR (MAX) NOT NULL,
    [CreatedBy]               INT            CONSTRAINT [df_pat_HistoryOfAbuse_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]               DATETIME2 (7)  CONSTRAINT [df_pat_HistoryOfAbuse_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]        NVARCHAR (MAX) NULL,
    [LastModifiedBy]          INT            NULL,
    [LastModifiedOn]          DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]   NVARCHAR (MAX) NULL,
    [IsActive]                BIT            CONSTRAINT [df_pat_HistoryOfAbuse_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]               BIT            CONSTRAINT [df_pat_HistoryOfAbuse_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]               INT            NULL,
    [DeletedOn]               DATETIME2 (7)  NULL,
    [DeletedIpAddress]        NVARCHAR (MAX) NULL,
    [ProgressNoteId]          INT            NULL,
    CONSTRAINT [PK_HistoryOfAbuse] PRIMARY KEY CLUSTERED ([HistoryOfAbuseId] ASC),
    CONSTRAINT [FK_HistoryOfAbuse_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_HistoryOfAbuse_ClientId]
    ON [pat].[HistoryOfAbuse]([ClientId] ASC);

