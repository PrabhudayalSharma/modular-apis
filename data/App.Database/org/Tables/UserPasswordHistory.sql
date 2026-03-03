CREATE TABLE [org].[UserPasswordHistory] (
    [Id]                    INT            IDENTITY (1, 1) NOT NULL,
    [UserId]                INT            NULL,
    [UserTypeId]            INT            NOT NULL,
    [Password]              NVARCHAR (500) NOT NULL,
    [LogDate]               DATETIME2 (7)  NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_org_UserPasswordHistory_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_org_UserPasswordHistory_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [IsActive]              BIT            CONSTRAINT [df_org_UserPasswordHistory_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_org_UserPasswordHistory_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    CONSTRAINT [PK_UserPasswordHistory] PRIMARY KEY CLUSTERED ([Id] ASC)
);





