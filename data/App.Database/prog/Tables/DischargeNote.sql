CREATE TABLE [prog].[DischargeNote] (
    [DischargeNoteId]       INT            IDENTITY (1, 1) NOT NULL,
    [OrganizationId]        INT            NULL,
    [ClientId]              INT            DEFAULT ((0)) NOT NULL,
    [StaffId]               INT            NULL,
    [AppointmentId]         INT            NULL,
    [ChiefComplaint]        VARCHAR (MAX)  NOT NULL,
    [DischargeDate]         DATETIME2 (7)  NULL,
    [TerminationReasonId]   INT            NULL,
    [TreatmentSummary]      VARCHAR (MAX)  NOT NULL,
    [AssessmentId]          INT            NULL,
    [Opportunities]         VARCHAR (MAX)  NOT NULL,
    [Signature]             VARCHAR (500)  NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_DischargeNote_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_DischargeNote_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_DischargeNote_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_DischargeNote_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [ProgressNotesId]       INT            NULL,
    [CoSignature]           NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_DischargeNote] PRIMARY KEY CLUSTERED ([DischargeNoteId] ASC),
    CONSTRAINT [FK_DischargeNote_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_DischargeNote_ProgressNotes_ProgressNotesId] FOREIGN KEY ([ProgressNotesId]) REFERENCES [prog].[ProgressNotes] ([ProgressNotesId])
);










GO
CREATE NONCLUSTERED INDEX [IX_DischargeNote_ProgressNotesId]
    ON [prog].[DischargeNote]([ProgressNotesId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_DischargeNote_ClientId]
    ON [prog].[DischargeNote]([ClientId] ASC);

