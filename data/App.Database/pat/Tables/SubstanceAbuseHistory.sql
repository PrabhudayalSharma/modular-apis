CREATE TABLE [pat].[SubstanceAbuseHistory] (
    [SubstanceAbuseHistoryId]    INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                   INT            NOT NULL,
    [AlcoholYearUsed]            NVARCHAR (MAX) NOT NULL,
    [AlcoholHighestUsed]         NVARCHAR (MAX) NOT NULL,
    [AlcoholCurrentUsed]         NVARCHAR (MAX) NOT NULL,
    [TobaccoYearUsed]            NVARCHAR (MAX) NOT NULL,
    [TobaccoHighestUsed]         NVARCHAR (MAX) NOT NULL,
    [TobaccoCurrentUsed]         NVARCHAR (MAX) NOT NULL,
    [OpioidsYearUsed]            NVARCHAR (MAX) NOT NULL,
    [OpioidsHighestUsed]         NVARCHAR (MAX) NOT NULL,
    [OpioidsCurrentUsed]         NVARCHAR (MAX) NOT NULL,
    [BenzodiazepinesYearUsed]    NVARCHAR (MAX) NOT NULL,
    [BenzodiazepinesHighestUsed] NVARCHAR (MAX) NOT NULL,
    [BenzodiazepinesCurrentUsed] NVARCHAR (MAX) NOT NULL,
    [CocaineYearUsed]            NVARCHAR (MAX) NOT NULL,
    [CocaineHighestUsed]         NVARCHAR (MAX) NOT NULL,
    [CocaineCurrentUsed]         NVARCHAR (MAX) NOT NULL,
    [MethamphetamineYearUsed]    NVARCHAR (MAX) NOT NULL,
    [MethamphetamineHighestUsed] NVARCHAR (MAX) NOT NULL,
    [MethamphetamineCurrentUsed] NVARCHAR (MAX) NOT NULL,
    [MarijuanaYearUsed]          NVARCHAR (MAX) NOT NULL,
    [MarijuanaHighestUsed]       NVARCHAR (MAX) NOT NULL,
    [MarijuanaCurrentUsed]       NVARCHAR (MAX) NOT NULL,
    [CreatedBy]                  INT            CONSTRAINT [df_pat_SubstanceAbuseHistory_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                  DATETIME2 (7)  CONSTRAINT [df_pat_SubstanceAbuseHistory_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]           NVARCHAR (MAX) NULL,
    [LastModifiedBy]             INT            NULL,
    [LastModifiedOn]             DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]      NVARCHAR (MAX) NULL,
    [IsActive]                   BIT            CONSTRAINT [df_pat_SubstanceAbuseHistory_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                  BIT            CONSTRAINT [df_pat_SubstanceAbuseHistory_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                  INT            NULL,
    [DeletedOn]                  DATETIME2 (7)  NULL,
    [DeletedIpAddress]           NVARCHAR (MAX) NULL,
    [NoSubstanceAbuseConcerns]   BIT            NULL,
    [NarrativeSummary]           NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [BlackoutsHx]                NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [InfectiousDiseaseHx]        NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [SubstanceHx]                NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [ProgressNoteId]             INT            NULL,
    CONSTRAINT [PK_SubstanceAbuseHistory] PRIMARY KEY CLUSTERED ([SubstanceAbuseHistoryId] ASC),
    CONSTRAINT [FK_SubstanceAbuseHistory_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_SubstanceAbuseHistory_ClientId]
    ON [pat].[SubstanceAbuseHistory]([ClientId] ASC);

