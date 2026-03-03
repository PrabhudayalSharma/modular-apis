CREATE TABLE [dbo].[Organizations] (
    [OrganizationId]        INT              IDENTITY (1, 1) NOT NULL,
    [UserName]              NVARCHAR (500)   NOT NULL,
    [Password]              NVARCHAR (500)   NOT NULL,
    [isLoginFirstTime]      BIT              NOT NULL,
    [Token]                 NVARCHAR (500)   NOT NULL,
    [ResetToken]            NVARCHAR (500)   NOT NULL,
    [CreatedBy]             INT              CONSTRAINT [df_dbo_Organizations_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)    CONSTRAINT [df_dbo_Organizations_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX)   NULL,
    [LastModifiedBy]        INT              NULL,
    [LastModifiedOn]        DATETIME2 (7)    NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX)   NULL,
    [IsActive]              BIT              CONSTRAINT [df_dbo_Organizations_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT              CONSTRAINT [df_dbo_Organizations_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT              NULL,
    [DeletedOn]             DATETIME2 (7)    NULL,
    [DeletedIpAddress]      NVARCHAR (MAX)   NULL,
    [Guid]                  UNIQUEIDENTIFIER NULL,
    [UserTimeZone]          NVARCHAR (3)     NULL,
    CONSTRAINT [PK_Organizations] PRIMARY KEY CLUSTERED ([OrganizationId] ASC)
);







