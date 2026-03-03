CREATE TABLE [prog].[MiscellaneousNote] (
    [MiscellaneousNoteId]       INT            IDENTITY (1, 1) NOT NULL,
    [OrganizationId]            INT            NULL,
    [ClientId]                  INT            NOT NULL,
    [StaffId]                   INT            NULL,
    [AppointmentId]             INT            NULL,
    [Opportunities]             VARCHAR (MAX)  NOT NULL,
    [MentalStatusExaminationId] INT            NULL,
    [AssessmentId]              INT            NULL,
    [SuicideAndPreventionId]    INT            NULL,
    [InformedConcent]           BIT            NOT NULL,
    [ClientAdvisedToCall]       BIT            NOT NULL,
    [ClientAdvisedToAdhere]     BIT            NOT NULL,
    [Signature]                 NVARCHAR (MAX) NOT NULL,
    [CreatedBy]                 INT            CONSTRAINT [df_prog_MiscellaneousNote_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                 DATETIME2 (7)  CONSTRAINT [df_prog_MiscellaneousNote_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]          NVARCHAR (MAX) NULL,
    [LastModifiedBy]            INT            NULL,
    [LastModifiedOn]            DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]     NVARCHAR (MAX) NULL,
    [IsActive]                  BIT            CONSTRAINT [df_prog_MiscellaneousNote_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                 BIT            CONSTRAINT [df_prog_MiscellaneousNote_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                 INT            NULL,
    [DeletedOn]                 DATETIME2 (7)  NULL,
    [DeletedIpAddress]          NVARCHAR (MAX) NULL,
    [ProgressNotesId]           INT            DEFAULT ((0)) NOT NULL,
    [Note]                      NVARCHAR (MAX) NULL,
    [CoSignature]               NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_MiscellaneousNote] PRIMARY KEY CLUSTERED ([MiscellaneousNoteId] ASC),
    CONSTRAINT [FK_MiscellaneousNote_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_MiscellaneousNote_ClientId]
    ON [prog].[MiscellaneousNote]([ClientId] ASC);

