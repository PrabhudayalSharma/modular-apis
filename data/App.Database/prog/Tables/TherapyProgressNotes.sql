CREATE TABLE [prog].[TherapyProgressNotes] (
    [TherapyProgressNotesId]         INT            IDENTITY (1, 1) NOT NULL,
    [OrganizationId]                 INT            NULL,
    [ClientId]                       INT            NOT NULL,
    [StaffId]                        INT            NULL,
    [AppointmentId]                  INT            NULL,
    [Opportunities]                  NVARCHAR (MAX) NOT NULL,
    [Homework]                       NVARCHAR (MAX) NOT NULL,
    [Signature]                      VARCHAR (500)  NOT NULL,
    [CreatedBy]                      INT            CONSTRAINT [df_prog_TherapyProgressNotes_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                      DATETIME2 (7)  CONSTRAINT [df_prog_TherapyProgressNotes_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]               NVARCHAR (MAX) NULL,
    [LastModifiedBy]                 INT            NULL,
    [LastModifiedOn]                 DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]          NVARCHAR (MAX) NULL,
    [IsActive]                       BIT            CONSTRAINT [df_prog_TherapyProgressNotes_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                      BIT            CONSTRAINT [df_prog_TherapyProgressNotes_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                      INT            NULL,
    [DeletedOn]                      DATETIME2 (7)  NULL,
    [DeletedIpAddress]               NVARCHAR (MAX) NULL,
    [IsInformedConsent]              BIT            DEFAULT (CONVERT([bit],(0))) NOT NULL,
    [IsPatientInfromedToCall]        BIT            DEFAULT (CONVERT([bit],(0))) NOT NULL,
    [IsPatientInfromedToPsychiatric] BIT            DEFAULT (CONVERT([bit],(0))) NOT NULL,
    [ProgressNotesId]                INT            NULL,
    [Note]                           NVARCHAR (MAX) NULL,
    [CoSignature]                    NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_TherapyProgressNotes] PRIMARY KEY CLUSTERED ([TherapyProgressNotesId] ASC),
    CONSTRAINT [FK_TherapyProgressNotes_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_TherapyProgressNotes_ProgressNotes_ProgressNotesId] FOREIGN KEY ([ProgressNotesId]) REFERENCES [prog].[ProgressNotes] ([ProgressNotesId])
);










GO
CREATE NONCLUSTERED INDEX [IX_TherapyProgressNotes_ProgressNotesId]
    ON [prog].[TherapyProgressNotes]([ProgressNotesId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_TherapyProgressNotes_ClientId]
    ON [prog].[TherapyProgressNotes]([ClientId] ASC);

