CREATE TABLE [dbo].[OrganizationsLog] (
    [LogId]                 BIGINT           IDENTITY (1, 1) NOT NULL,
    [OrganizationId]        INT              NULL,
    [UserName]              NVARCHAR (500)   NOT NULL,
    [Password]              NVARCHAR (500)   NOT NULL,
    [isLoginFirstTime]      BIT              NOT NULL,
    [Token]                 NVARCHAR (500)   NOT NULL,
    [ResetToken]            NVARCHAR (500)   NOT NULL,
    [CreatedBy]             INT              NOT NULL,
    [CreatedOn]             DATETIME2 (7)    NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX)   NULL,
    [LastModifiedBy]        INT              NULL,
    [LastModifiedOn]        DATETIME2 (7)    NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX)   NULL,
    [IsActive]              BIT              NOT NULL,
    [IsDeleted]             BIT              NOT NULL,
    [DeletedBy]             INT              NULL,
    [DeletedOn]             DATETIME2 (7)    NULL,
    [DeletedIpAddress]      NVARCHAR (MAX)   NULL,
    [Guid]                  UNIQUEIDENTIFIER NULL,
    [UserTimeZone]          NVARCHAR (3)     NULL,
    PRIMARY KEY CLUSTERED ([LogId] ASC)
);

