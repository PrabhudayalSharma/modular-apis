CREATE TABLE [org].[CalendarTrackRecords] (
    [CalendarTrackRecordsId] INT            IDENTITY (1, 1) NOT NULL,
    [UserTypeId]             INT            NOT NULL,
    [UserId]                 INT            NOT NULL,
    [LocationId]             INT            NOT NULL,
    [AppointmentTypeId]      INT            NOT NULL,
    [CurrentWorkingDate]     VARCHAR (100)  NULL,
    [CalendarViewType]       VARCHAR (10)   NULL,
    [CreatedBy]              INT            CONSTRAINT [df_org_CalendarTrackRecords_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]              DATETIME2 (7)  CONSTRAINT [df_org_CalendarTrackRecords_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]       NVARCHAR (MAX) NULL,
    [LastModifiedBy]         INT            NULL,
    [LastModifiedOn]         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]  NVARCHAR (MAX) NULL,
    [IsActive]               BIT            CONSTRAINT [df_org_CalendarTrackRecords_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]              BIT            CONSTRAINT [df_org_CalendarTrackRecords_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]              INT            NULL,
    [DeletedOn]              DATETIME2 (7)  NULL,
    [DeletedIpAddress]       NVARCHAR (MAX) NULL,
    [SlotViewId]             INT            NULL,
    CONSTRAINT [PK_CalendarTrackRecords] PRIMARY KEY CLUSTERED ([CalendarTrackRecordsId] ASC)
);



