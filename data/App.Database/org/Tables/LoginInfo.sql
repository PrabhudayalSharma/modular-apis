CREATE TABLE [org].[LoginInfo] (
    [Id]                     INT            IDENTITY (1, 1) NOT NULL,
    [LoginUserId]            NVARCHAR (MAX) NULL,
    [LoginUserName]          NVARCHAR (MAX) NULL,
    [LoginUserIP]            NVARCHAR (MAX) NULL,
    [LoginTime]              DATETIME2 (7)  NULL,
    [LoginStatus]            NVARCHAR (MAX) NULL,
    [LoginAccessFailedCount] INT            NOT NULL,
    [IsUserLocked]           BIT            NOT NULL,
    [DeviceId]               NVARCHAR (MAX) NULL,
    [CreatedBy]              INT            CONSTRAINT [df_org_LoginInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]              DATETIME2 (7)  CONSTRAINT [df_org_LoginInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]       NVARCHAR (MAX) NULL,
    [DeletedBy]              INT            NULL,
    [DeletedIpAddress]       NVARCHAR (MAX) NULL,
    [DeletedOn]              DATETIME2 (7)  NULL,
    [IsActive]               BIT            CONSTRAINT [df_org_LoginInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]              BIT            CONSTRAINT [df_org_LoginInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]         INT            NULL,
    [LastModifiedIpAddress]  NVARCHAR (MAX) NULL,
    [LastModifiedOn]         DATETIME2 (7)  NULL,
    [LogoutTime]             DATETIME2 (7)  NULL,
    CONSTRAINT [PK_LoginInfo] PRIMARY KEY CLUSTERED ([Id] ASC)
);





