CREATE TABLE [pat].[ClientAppointmentHistory] (
    [AppointmentHistoryId]  INT             IDENTITY (1, 1) NOT NULL,
    [ClientId]              INT             NOT NULL,
    [OrgMemberId]           INT             NOT NULL,
    [AppointmentId]         INT             NULL,
    [StatusId]              INT             NULL,
    [StatusName]            NVARCHAR (MAX)  NOT NULL,
    [Reason]                NVARCHAR (MAX)  NOT NULL,
    [RescheduleCharge]      DECIMAL (18, 2) NULL,
    [CreatedBy]             INT             CONSTRAINT [df_pat_PatientAppointmentHistory_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)   CONSTRAINT [df_pat_PatientAppointmentHistory_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX)  NULL,
    [LastModifiedBy]        INT             NULL,
    [LastModifiedOn]        DATETIME2 (7)   NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX)  NULL,
    [IsActive]              BIT             CONSTRAINT [df_pat_PatientAppointmentHistory_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT             CONSTRAINT [df_pat_PatientAppointmentHistory_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT             NULL,
    [DeletedOn]             DATETIME2 (7)   NULL,
    [DeletedIpAddress]      NVARCHAR (MAX)  NULL,
    [EndTime]               NVARCHAR (MAX)  DEFAULT (N'') NOT NULL,
    [StartDate]             DATETIME2 (7)   NULL,
    [StartTime]             NVARCHAR (MAX)  DEFAULT (N'') NOT NULL,
    CONSTRAINT [PK_PatientAppointmentHistory] PRIMARY KEY CLUSTERED ([AppointmentHistoryId] ASC),
    CONSTRAINT [FK_ClientAppointmentHistory_ClientAppointments_AppointmentId] FOREIGN KEY ([AppointmentId]) REFERENCES [pat].[ClientAppointments] ([AppointmentId]),
    CONSTRAINT [FK_PatientAppointmentHistory_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PatientAppointmentHistory_OrgMemberInfo_OrgMemberId] FOREIGN KEY ([OrgMemberId]) REFERENCES [org].[OrgMemberInfo] ([OrgMemberId]) ON DELETE CASCADE
);


GO
CREATE NONCLUSTERED INDEX [IX_ClientAppointmentHistory_OrgMemberId]
    ON [pat].[ClientAppointmentHistory]([OrgMemberId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_ClientAppointmentHistory_ClientId]
    ON [pat].[ClientAppointmentHistory]([ClientId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_ClientAppointmentHistory_AppointmentId]
    ON [pat].[ClientAppointmentHistory]([AppointmentId] ASC);

