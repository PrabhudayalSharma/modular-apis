CREATE TABLE [prog].[ProgressNotes] (
    [ProgressNotesId]          INT            IDENTITY (1, 1) NOT NULL,
    [ProgressNotesTitle]       VARCHAR (100)  NOT NULL,
    [ProgressNotesDescription] VARCHAR (100)  NOT NULL,
    [ProgressNoteTypeId]       INT            NOT NULL,
    [ClientId]                 INT            NOT NULL,
    [ProviderId]               INT            NULL,
    [CPTCode]                  VARCHAR (50)   NULL,
    [Status]                   VARCHAR (50)   NOT NULL,
    [CreatedBy]                INT            CONSTRAINT [df_prog_prog_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                DATETIME2 (7)  CONSTRAINT [df_prog_prog_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]         NVARCHAR (MAX) NULL,
    [LastModifiedBy]           INT            NULL,
    [LastModifiedOn]           DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]    NVARCHAR (MAX) NULL,
    [IsActive]                 BIT            CONSTRAINT [df_prog_prog_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                BIT            CONSTRAINT [df_prog_prog_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                INT            NULL,
    [DeletedOn]                DATETIME2 (7)  NULL,
    [DeletedIpAddress]         NVARCHAR (MAX) NULL,
    [AppointmentId]            INT            NULL,
    [RecurringAppointmentId]   INT            NULL,
    [AppointmentDate]          DATETIME2 (7)  NULL,
    [FileUrl]                  NVARCHAR (MAX) NULL,
    [OrganizationId]           INT            NULL,
    [SignOn]                   DATETIME2 (7)  NULL,
    [RevisitId]                INT            NULL,
    [CoProviderId]             INT            NULL,
    [CoSignOn]                 DATETIME2 (7)  NULL,
    [IsCoSign]                 BIT            DEFAULT (CONVERT([bit],(0))) NOT NULL,
    [RejectionReason]          NVARCHAR (MAX) NULL,
    [SignByType]               INT            NULL,
    [VersionId]                INT            DEFAULT (NULL) NULL,
    CONSTRAINT [PK_ProgressNotes] PRIMARY KEY CLUSTERED ([ProgressNotesId] ASC),
    CONSTRAINT [FK_ProgressNotes_ClientAppointments_AppointmentId] FOREIGN KEY ([AppointmentId]) REFERENCES [pat].[ClientAppointments] ([AppointmentId]),
    CONSTRAINT [FK_ProgressNotes_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ProgressNotes_OrgMemberInfo_ProviderId] FOREIGN KEY ([ProviderId]) REFERENCES [org].[OrgMemberInfo] ([OrgMemberId]),
    CONSTRAINT [FK_ProgressNotes_RecurringAppointment_RecurringAppointmentId] FOREIGN KEY ([RecurringAppointmentId]) REFERENCES [pat].[RecurringAppointment] ([RecurringAppointmentId])
);






GO
CREATE NONCLUSTERED INDEX [IX_ProgressNotes_RecurringAppointmentId]
    ON [prog].[ProgressNotes]([RecurringAppointmentId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_ProgressNotes_ProviderId]
    ON [prog].[ProgressNotes]([ProviderId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_ProgressNotes_ClientId]
    ON [prog].[ProgressNotes]([ClientId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_ProgressNotes_AppointmentId]
    ON [prog].[ProgressNotes]([AppointmentId] ASC);

