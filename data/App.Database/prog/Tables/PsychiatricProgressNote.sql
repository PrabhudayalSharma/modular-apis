CREATE TABLE [prog].[PsychiatricProgressNote] (
    [PsychiatricProgressNoteId] INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                  INT            NOT NULL,
    [OrganizationId]            INT            NULL,
    [StaffId]                   INT            NULL,
    [AppointmentId]             INT            NULL,
    [ChiefComplaint]            NVARCHAR (MAX) NULL,
    [HistoryOfPresentIlliness]  NVARCHAR (MAX) NULL,
    [UpdatesToHistory]          NVARCHAR (MAX) NULL,
    [PsychotherapyId]           INT            NULL,
    [ModalityId]                INT            NULL,
    [Goal]                      NVARCHAR (MAX) NULL,
    [Focus]                     NVARCHAR (MAX) NULL,
    [InformedConcent]           BIT            NOT NULL,
    [ClientAdvisedToCall]       BIT            NOT NULL,
    [ClientAdvisedToAdhere]     BIT            NOT NULL,
    [Signature]                 VARCHAR (500)  NOT NULL,
    [ProgressNotesId]           INT            NULL,
    [CreatedBy]                 INT            CONSTRAINT [df_prog_PsychiatricProgressNote_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                 DATETIME2 (7)  CONSTRAINT [df_prog_PsychiatricProgressNote_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]          NVARCHAR (MAX) NULL,
    [LastModifiedBy]            INT            NULL,
    [LastModifiedOn]            DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]     NVARCHAR (MAX) NULL,
    [IsActive]                  BIT            CONSTRAINT [df_prog_PsychiatricProgressNote_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                 BIT            CONSTRAINT [df_prog_PsychiatricProgressNote_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                 INT            NULL,
    [DeletedOn]                 DATETIME2 (7)  NULL,
    [DeletedIpAddress]          NVARCHAR (MAX) NULL,
    [ClientAdvised]             VARCHAR (MAX)  NULL,
    [DeniesUpdatesToHistory]    BIT            NULL,
    [Note]                      NVARCHAR (MAX) NULL,
    [CoSignature]               NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_PsychiatricProgressNote] PRIMARY KEY CLUSTERED ([PsychiatricProgressNoteId] ASC),
    CONSTRAINT [FK_PsychiatricProgressNote_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PsychiatricProgressNote_ProgressNotes_ProgressNotesId] FOREIGN KEY ([ProgressNotesId]) REFERENCES [prog].[ProgressNotes] ([ProgressNotesId])
);










GO
CREATE NONCLUSTERED INDEX [IX_PsychiatricProgressNote_ProgressNotesId]
    ON [prog].[PsychiatricProgressNote]([ProgressNotesId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_PsychiatricProgressNote_ClientId]
    ON [prog].[PsychiatricProgressNote]([ClientId] ASC);

