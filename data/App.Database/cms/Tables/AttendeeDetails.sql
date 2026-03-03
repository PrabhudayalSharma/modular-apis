CREATE TABLE [cms].[AttendeeDetails] (
    [AttendeeId]            INT            IDENTITY (1, 1) NOT NULL,
    [AttendeeName]          NVARCHAR (MAX) NULL,
    [MeetingName]           NVARCHAR (450) NOT NULL,
    [Role]                  INT            NOT NULL,
    [AttendeeUID]           NVARCHAR (MAX) NULL,
    [CreatedBy]             INT            CONSTRAINT [df_cms_AttendeeDetails_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_cms_AttendeeDetails_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_cms_AttendeeDetails_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_cms_AttendeeDetails_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_AttendeeDetails] PRIMARY KEY CLUSTERED ([AttendeeId] ASC)
);



