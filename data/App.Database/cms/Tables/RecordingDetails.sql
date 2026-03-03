CREATE TABLE [cms].[RecordingDetails] (
    [RecordingId]           INT            IDENTITY (1, 1) NOT NULL,
    [MeetingId]             INT            NOT NULL,
    [StartTime]             DATETIME2 (7)  NULL,
    [CreatedBy]             INT            CONSTRAINT [df_cms_RecordingDetails_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_cms_RecordingDetails_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_cms_RecordingDetails_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_cms_RecordingDetails_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [EndTime]               DATETIME2 (7)  NULL,
    [IsRecordingStarted]    BIT            DEFAULT (CONVERT([bit],(0))) NOT NULL,
    [RecordingInfo]         NVARCHAR (MAX) NULL,
    [taskId]                NVARCHAR (MAX) NOT NULL,
    CONSTRAINT [PK_RecordingDetails] PRIMARY KEY CLUSTERED ([RecordingId] ASC),
    CONSTRAINT [FK_RecordingDetails_MeetingDetails_MeetingId] FOREIGN KEY ([MeetingId]) REFERENCES [cms].[MeetingDetails] ([MeetingId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_RecordingDetails_MeetingId]
    ON [cms].[RecordingDetails]([MeetingId] ASC);

