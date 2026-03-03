CREATE TABLE [dbo].[OrganizationDatabaseDetail] (
    [DatabaseDetailId]      INT              IDENTITY (1, 1) NOT NULL,
    [ServerName]            NVARCHAR (100)   NOT NULL,
    [DatabaseName]          NVARCHAR (100)   NOT NULL,
    [UserName]              NVARCHAR (500)   NOT NULL,
    [Password]              NVARCHAR (500)   NOT NULL,
    [ConnectionString]      NVARCHAR (MAX)   NOT NULL,
    [IsCentralised]         BIT              NOT NULL,
    [CreatedBy]             INT              CONSTRAINT [df_dbo_OrganizationDatabaseDetail_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)    CONSTRAINT [df_dbo_OrganizationDatabaseDetail_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX)   NULL,
    [LastModifiedBy]        INT              NULL,
    [LastModifiedOn]        DATETIME2 (7)    NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX)   NULL,
    [IsActive]              BIT              CONSTRAINT [df_dbo_OrganizationDatabaseDetail_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT              CONSTRAINT [df_dbo_OrganizationDatabaseDetail_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT              NULL,
    [DeletedOn]             DATETIME2 (7)    NULL,
    [DeletedIpAddress]      NVARCHAR (MAX)   NULL,
    [Guid]                  UNIQUEIDENTIFIER NOT NULL,
    [VersionId]             INT              NULL,
    CONSTRAINT [PK_OrganizationDatabaseDetail] PRIMARY KEY CLUSTERED ([DatabaseDetailId] ASC)
);





