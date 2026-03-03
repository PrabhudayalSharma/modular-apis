CREATE TABLE [prog].[HistoryOfPresentIllness] (
    [HistoryOfPresentIllnessId]   INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                    INT            NOT NULL,
    [SymptomData]                 VARCHAR (MAX)  NOT NULL,
    [CreatedBy]                   INT            CONSTRAINT [df_prog_HistoryOfPresentIllness_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                   DATETIME2 (7)  CONSTRAINT [df_prog_HistoryOfPresentIllness_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]            NVARCHAR (MAX) NULL,
    [LastModifiedBy]              INT            NULL,
    [LastModifiedOn]              DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]       NVARCHAR (MAX) NULL,
    [IsActive]                    BIT            CONSTRAINT [df_prog_HistoryOfPresentIllness_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                   BIT            CONSTRAINT [df_prog_HistoryOfPresentIllness_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                   INT            NULL,
    [DeletedOn]                   DATETIME2 (7)  NULL,
    [DeletedIpAddress]            NVARCHAR (MAX) NULL,
    [IllnessType]                 VARCHAR (400)  NULL,
    [HistoryOfPresentIllnessText] NVARCHAR (MAX) NOT NULL,
    [PertinentNegatives]          VARCHAR (500)  NOT NULL,
    [ProgressNotesId]             INT            DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_HistoryOfPresentIllness] PRIMARY KEY CLUSTERED ([HistoryOfPresentIllnessId] ASC),
    CONSTRAINT [FK_HistoryOfPresentIllness_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_HistoryOfPresentIllness_ClientId]
    ON [prog].[HistoryOfPresentIllness]([ClientId] ASC);

