CREATE TABLE [prog].[PsychiatricEvaluationTable] (
    [PsychiatricEvaluationId]        INT            IDENTITY (1, 1) NOT NULL,
    [ChiefComplaint]                 VARCHAR (MAX)  NOT NULL,
    [isInformedConsent]              BIT            DEFAULT (CONVERT([bit],(0))) NOT NULL,
    [isPatientInfromedTocall]        BIT            DEFAULT (CONVERT([bit],(0))) NOT NULL,
    [isPatientInfromedToPsychiatric] BIT            DEFAULT (CONVERT([bit],(0))) NOT NULL,
    [ClientAdvised]                  VARCHAR (MAX)  NOT NULL,
    [ClientId]                       INT            NOT NULL,
    [CreatedBy]                      INT            CONSTRAINT [df_prog_PsychiatricEvaluationTable_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                      DATETIME2 (7)  CONSTRAINT [df_prog_PsychiatricEvaluationTable_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]               NVARCHAR (MAX) NULL,
    [LastModifiedBy]                 INT            NULL,
    [LastModifiedOn]                 DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]          NVARCHAR (MAX) NULL,
    [IsActive]                       BIT            CONSTRAINT [df_prog_PsychiatricEvaluationTable_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                      BIT            CONSTRAINT [df_prog_PsychiatricEvaluationTable_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                      INT            NULL,
    [DeletedOn]                      DATETIME2 (7)  NULL,
    [DeletedIpAddress]               NVARCHAR (MAX) NULL,
    [Signature]                      NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [ProgressNotesId]                INT            NULL,
    [Focus]                          NVARCHAR (MAX) NULL,
    [Goal]                           NVARCHAR (MAX) NULL,
    [ModalityId]                     INT            NULL,
    [PsychotherapyId]                INT            NULL,
    [Note]                           NVARCHAR (MAX) NULL,
    [CoSignature]                    NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_PsychiatricEvaluationTable] PRIMARY KEY CLUSTERED ([PsychiatricEvaluationId] ASC),
    CONSTRAINT [FK_PsychiatricEvaluationTable_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PsychiatricEvaluationTable_ProgressNotes_ProgressNotesId] FOREIGN KEY ([ProgressNotesId]) REFERENCES [prog].[ProgressNotes] ([ProgressNotesId])
);










GO
CREATE NONCLUSTERED INDEX [IX_PsychiatricEvaluationTable_ProgressNotesId]
    ON [prog].[PsychiatricEvaluationTable]([ProgressNotesId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_PsychiatricEvaluationTable_ClientId]
    ON [prog].[PsychiatricEvaluationTable]([ClientId] ASC);

