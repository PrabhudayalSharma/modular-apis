CREATE TABLE [pat].[PsychiatricHistory] (
    [PsychiatricHistoryId]          INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                      INT            NOT NULL,
    [ReasonForAppointment]          NVARCHAR (MAX) NULL,
    [PreviousPsychiatricProvider]   NVARCHAR (MAX) NULL,
    [NameCurrentTherapist]          NVARCHAR (MAX) NULL,
    [IsPreviousPsychiatric]         BIT            NOT NULL,
    [ReasonAttemptSuicide]          NVARCHAR (MAX) NULL,
    [IsAttemptSuicide]              BIT            NOT NULL,
    [EatingDisorder]                NVARCHAR (MAX) NULL,
    [IsSelfMutilation]              BIT            NOT NULL,
    [IssuesCuttingSelfMutilation]   NVARCHAR (MAX) NULL,
    [CreatedBy]                     INT            CONSTRAINT [df_pat_PsychiatricHistory_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                     DATETIME2 (7)  CONSTRAINT [df_pat_PsychiatricHistory_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]              NVARCHAR (MAX) NULL,
    [LastModifiedBy]                INT            NULL,
    [LastModifiedOn]                DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]         NVARCHAR (MAX) NULL,
    [IsActive]                      BIT            CONSTRAINT [df_pat_PsychiatricHistory_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                     BIT            CONSTRAINT [df_pat_PsychiatricHistory_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                     INT            NULL,
    [DeletedOn]                     DATETIME2 (7)  NULL,
    [DeletedIpAddress]              NVARCHAR (MAX) NULL,
    [DatesOfPreviousPsychiatric]    NVARCHAR (MAX) NULL,
    [NarrativeSummary]              NVARCHAR (MAX) NULL,
    [CurrentPsychotropicUse]        NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [PreviousOutputTreatment]       NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [PreviousPsychotropicUse]       NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [PsychiatricInpatientTreatment] NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [SubAbuseInpatientTreatment]    NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [ProgressNoteId]                INT            NULL,
    CONSTRAINT [PK_PsychiatricHistory] PRIMARY KEY CLUSTERED ([PsychiatricHistoryId] ASC),
    CONSTRAINT [FK_PsychiatricHistory_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_PsychiatricHistory_ClientId]
    ON [pat].[PsychiatricHistory]([ClientId] ASC);

