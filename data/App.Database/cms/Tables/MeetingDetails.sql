CREATE TABLE [cms].[MeetingDetails] (
    [MeetingId]             INT            IDENTITY (1, 1) NOT NULL,
    [AppointmentId]         INT            NOT NULL,
    [MeetingName]           NVARCHAR (450) NOT NULL,
    [MeetingDuration]       TIME (7)       NULL,
    [MeetingStartTime]      DATETIME2 (7)  NULL,
    [MeetingStatus]         INT            NULL,
    [CreatedBy]             INT            CONSTRAINT [df_cms_MeetingDetails_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_cms_MeetingDetails_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_cms_MeetingDetails_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_cms_MeetingDetails_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [email]                 NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_MeetingDetails] PRIMARY KEY CLUSTERED ([MeetingId] ASC),
    CONSTRAINT [FK_MeetingDetails_ClientAppointments_AppointmentId] FOREIGN KEY ([AppointmentId]) REFERENCES [pat].[ClientAppointments] ([AppointmentId]) ON DELETE CASCADE,
    CONSTRAINT [AK_MeetingDetails_MeetingName] UNIQUE NONCLUSTERED ([MeetingName] ASC)
);








GO
CREATE NONCLUSTERED INDEX [IX_MeetingDetails_AppointmentId]
    ON [cms].[MeetingDetails]([AppointmentId] ASC);

