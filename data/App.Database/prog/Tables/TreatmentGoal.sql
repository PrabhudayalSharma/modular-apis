CREATE TABLE [prog].[TreatmentGoal] (
    [TreatmentId]           INT            IDENTITY (1, 1) NOT NULL,
    [TreatmentGoalSet]      VARCHAR (50)   NOT NULL,
    [Interventions]         VARCHAR (50)   NOT NULL,
    [progressEvaluation]    VARCHAR (50)   NOT NULL,
    [ClientId]              INT            NULL,
    [OrgMemberId]           INT            NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_TreatmentGoal_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_TreatmentGoal_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_TreatmentGoal_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_TreatmentGoal_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [ProgressNoteId]        INT            NULL,
    CONSTRAINT [PK_TreatmentGoal] PRIMARY KEY CLUSTERED ([TreatmentId] ASC),
    CONSTRAINT [FK_TreatmentGoal_ProgressNotes_ProgressNoteId] FOREIGN KEY ([ProgressNoteId]) REFERENCES [prog].[ProgressNotes] ([ProgressNotesId])
);










GO
CREATE NONCLUSTERED INDEX [IX_TreatmentGoal_ProgressNoteId]
    ON [prog].[TreatmentGoal]([ProgressNoteId] ASC);

