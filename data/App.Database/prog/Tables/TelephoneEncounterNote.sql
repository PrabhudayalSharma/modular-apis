CREATE TABLE [prog].[TelephoneEncounterNote] (
    [TelephoneEncounterNoteId] INT            IDENTITY (1, 1) NOT NULL,
    [OrganizationId]           INT            NULL,
    [ClientId]                 INT            DEFAULT ((0)) NOT NULL,
    [StaffId]                  INT            NULL,
    [AppointmentId]            INT            NULL,
    [Date]                     DATETIME2 (7)  NULL,
    [StartTime]                DATETIME2 (7)  NULL,
    [EndTime]                  DATETIME2 (7)  NULL,
    [PatientDetails]           VARCHAR (MAX)  NOT NULL,
    [AssessmentId]             INT            NULL,
    [InformedConcent]          BIT            NOT NULL,
    [ClientAdvisedToCall]      BIT            NOT NULL,
    [ClientAdvisedToAdhere]    BIT            NOT NULL,
    [Signature]                VARCHAR (500)  NOT NULL,
    [CreatedBy]                INT            CONSTRAINT [df_prog_TelephoneEncounterNote_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                DATETIME2 (7)  CONSTRAINT [df_prog_TelephoneEncounterNote_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]         NVARCHAR (MAX) NULL,
    [LastModifiedBy]           INT            NULL,
    [LastModifiedOn]           DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]    NVARCHAR (MAX) NULL,
    [IsActive]                 BIT            CONSTRAINT [df_prog_TelephoneEncounterNote_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                BIT            CONSTRAINT [df_prog_TelephoneEncounterNote_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                INT            NULL,
    [DeletedOn]                DATETIME2 (7)  NULL,
    [DeletedIpAddress]         NVARCHAR (MAX) NULL,
    [ProgressNotesId]          INT            NULL,
    [Note]                     NVARCHAR (MAX) NULL,
    [CoSignature]              NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_TelephoneEncounterNote] PRIMARY KEY CLUSTERED ([TelephoneEncounterNoteId] ASC),
    CONSTRAINT [FK_TelephoneEncounterNote_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_TelephoneEncounterNote_ProgressNotes_ProgressNotesId] FOREIGN KEY ([ProgressNotesId]) REFERENCES [prog].[ProgressNotes] ([ProgressNotesId])
);










GO
CREATE NONCLUSTERED INDEX [IX_TelephoneEncounterNote_ProgressNotesId]
    ON [prog].[TelephoneEncounterNote]([ProgressNotesId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_TelephoneEncounterNote_ClientId]
    ON [prog].[TelephoneEncounterNote]([ClientId] ASC);

