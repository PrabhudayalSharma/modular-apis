CREATE TABLE [prog].[TherapyIntakeNotes] (
    [TherapyIntakeNotesId]           INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                       INT            NOT NULL,
    [OrganizationId]                 INT            NULL,
    [HistoryIllness]                 VARCHAR (MAX)  NOT NULL,
    [Opportunities]                  VARCHAR (MAX)  NOT NULL,
    [CreatedBy]                      INT            CONSTRAINT [df_prog_TherapyIntakeNotes_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                      DATETIME2 (7)  CONSTRAINT [df_prog_TherapyIntakeNotes_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]               NVARCHAR (MAX) NULL,
    [LastModifiedBy]                 INT            NULL,
    [LastModifiedOn]                 DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]          NVARCHAR (MAX) NULL,
    [IsActive]                       BIT            CONSTRAINT [df_prog_TherapyIntakeNotes_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                      BIT            CONSTRAINT [df_prog_TherapyIntakeNotes_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                      INT            NULL,
    [DeletedOn]                      DATETIME2 (7)  NULL,
    [DeletedIpAddress]               NVARCHAR (MAX) NULL,
    [AppointmentId]                  INT            NULL,
    [Signature]                      VARCHAR (500)  NOT NULL,
    [StaffId]                        INT            NULL,
    [SuicideRiskPreventionId]        VARCHAR (MAX)  NOT NULL,
    [isInformedConsent]              INT            NULL,
    [isPatientInfromedToPsychiatric] INT            NULL,
    [isPatientInfromedTocall]        INT            NULL,
    [ProgressNotesId]                INT            NULL,
    [Note]                           NVARCHAR (MAX) NULL,
    [CoSignature]                    NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_TherapyIntakeNotes] PRIMARY KEY CLUSTERED ([TherapyIntakeNotesId] ASC),
    CONSTRAINT [FK_TherapyIntakeNotes_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_TherapyIntakeNotes_ProgressNotes_ProgressNotesId] FOREIGN KEY ([ProgressNotesId]) REFERENCES [prog].[ProgressNotes] ([ProgressNotesId])
);










GO
CREATE NONCLUSTERED INDEX [IX_TherapyIntakeNotes_ProgressNotesId]
    ON [prog].[TherapyIntakeNotes]([ProgressNotesId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_TherapyIntakeNotes_ClientId]
    ON [prog].[TherapyIntakeNotes]([ClientId] ASC);

