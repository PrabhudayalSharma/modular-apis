CREATE TABLE [prog].[LateCancellation] (
    [LateCancellationId]    INT            IDENTITY (1, 1) NOT NULL,
    [OrganizationId]        INT            NULL,
    [ClientId]              INT            NOT NULL,
    [StaffId]               INT            NOT NULL,
    [AppointmentId]         INT            NOT NULL,
    [ReasonId]              INT            NOT NULL,
    [Notice]                VARCHAR (200)  NOT NULL,
    [Narrative]             VARCHAR (MAX)  NOT NULL,
    [AssesmentId]           INT            NULL,
    [AssessmentId]          INT            NOT NULL,
    [Signature]             VARCHAR (500)  NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_LateCancellation_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_LateCancellation_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_LateCancellation_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_LateCancellation_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [ProgressNotesId]       INT            NULL,
    [CoSignature]           NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_LateCancellation] PRIMARY KEY CLUSTERED ([LateCancellationId] ASC),
    CONSTRAINT [FK_LateCancellation_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_LateCancellation_ProgressNotes_ProgressNotesId] FOREIGN KEY ([ProgressNotesId]) REFERENCES [prog].[ProgressNotes] ([ProgressNotesId])
);










GO
CREATE NONCLUSTERED INDEX [IX_LateCancellation_ProgressNotesId]
    ON [prog].[LateCancellation]([ProgressNotesId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_LateCancellation_ClientId]
    ON [prog].[LateCancellation]([ClientId] ASC);

