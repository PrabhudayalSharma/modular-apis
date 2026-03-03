CREATE TABLE [pat].[OtherSubstancesAbuseHistory] (
    [OtherSubstancesAbuseHistoryId] INT            IDENTITY (1, 1) NOT NULL,
    [SubstanceAbuseHistoryId]       INT            NOT NULL,
    [YearUsed]                      NVARCHAR (MAX) NOT NULL,
    [HighestUsed]                   NVARCHAR (MAX) NOT NULL,
    [CurrentUsed]                   NVARCHAR (MAX) NOT NULL,
    [HistoryOfDetox]                NVARCHAR (MAX) NOT NULL,
    [LegalConsequences]             NVARCHAR (MAX) NOT NULL,
    [CreatedBy]                     INT            CONSTRAINT [df_pat_OtherSubstancesAbuseHistory_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                     DATETIME2 (7)  CONSTRAINT [df_pat_OtherSubstancesAbuseHistory_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]              NVARCHAR (MAX) NULL,
    [LastModifiedBy]                INT            NULL,
    [LastModifiedOn]                DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]         NVARCHAR (MAX) NULL,
    [IsActive]                      BIT            CONSTRAINT [df_pat_OtherSubstancesAbuseHistory_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                     BIT            CONSTRAINT [df_pat_OtherSubstancesAbuseHistory_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                     INT            NULL,
    [DeletedOn]                     DATETIME2 (7)  NULL,
    [DeletedIpAddress]              NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_OtherSubstancesAbuseHistory] PRIMARY KEY CLUSTERED ([OtherSubstancesAbuseHistoryId] ASC),
    CONSTRAINT [FK_OtherSubstancesAbuseHistory_SubstanceAbuseHistory_SubstanceAbuseHistoryId] FOREIGN KEY ([SubstanceAbuseHistoryId]) REFERENCES [pat].[SubstanceAbuseHistory] ([SubstanceAbuseHistoryId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_OtherSubstancesAbuseHistory_SubstanceAbuseHistoryId]
    ON [pat].[OtherSubstancesAbuseHistory]([SubstanceAbuseHistoryId] ASC);

