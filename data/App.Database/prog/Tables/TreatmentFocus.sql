CREATE TABLE [prog].[TreatmentFocus] (
    [TreatmentFocusId]      INT            IDENTITY (1, 1) NOT NULL,
    [Focus]                 VARCHAR (450)  NOT NULL,
    [Goals]                 VARCHAR (450)  NOT NULL,
    [Strengths]             VARCHAR (450)  NOT NULL,
    [Interventions]         VARCHAR (450)  NOT NULL,
    [ClientComments]        VARCHAR (450)  NOT NULL,
    [ClientId]              INT            NULL,
    [OrgMemberId]           INT            NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_TreatmentFocus_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_TreatmentFocus_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_TreatmentFocus_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_TreatmentFocus_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [ProgressNoteId]        INT            NULL,
    CONSTRAINT [PK_TreatmentFocus] PRIMARY KEY CLUSTERED ([TreatmentFocusId] ASC),
    CONSTRAINT [FK_TreatmentFocus_ProgressNotes_ProgressNoteId] FOREIGN KEY ([ProgressNoteId]) REFERENCES [prog].[ProgressNotes] ([ProgressNotesId])
);










GO
CREATE NONCLUSTERED INDEX [IX_TreatmentFocus_ProgressNoteId]
    ON [prog].[TreatmentFocus]([ProgressNoteId] ASC);

