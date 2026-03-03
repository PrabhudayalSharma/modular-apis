CREATE TABLE [org].[CalenderSelectedProviders] (
    [CalenderSelectedProvidersId] INT            IDENTITY (1, 1) NOT NULL,
    [CalendarTrackRecordsId]      INT            NOT NULL,
    [ProviderId]                  INT            NOT NULL,
    [CreatedBy]                   INT            CONSTRAINT [df_org_CalenderSelectedProviders_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                   DATETIME2 (7)  CONSTRAINT [df_org_CalenderSelectedProviders_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]            NVARCHAR (MAX) NULL,
    [LastModifiedBy]              INT            NULL,
    [LastModifiedOn]              DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]       NVARCHAR (MAX) NULL,
    [IsActive]                    BIT            CONSTRAINT [df_org_CalenderSelectedProviders_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                   BIT            CONSTRAINT [df_org_CalenderSelectedProviders_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                   INT            NULL,
    [DeletedOn]                   DATETIME2 (7)  NULL,
    [DeletedIpAddress]            NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_CalenderSelectedProviders] PRIMARY KEY CLUSTERED ([CalenderSelectedProvidersId] ASC),
    CONSTRAINT [FK_CalenderSelectedProviders_CalendarTrackRecords_CalendarTrackRecordsId] FOREIGN KEY ([CalendarTrackRecordsId]) REFERENCES [org].[CalendarTrackRecords] ([CalendarTrackRecordsId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_CalenderSelectedProviders_CalendarTrackRecordsId]
    ON [org].[CalenderSelectedProviders]([CalendarTrackRecordsId] ASC);

