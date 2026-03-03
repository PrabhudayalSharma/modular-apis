CREATE TABLE [org].[EducationContents] (
    [EContentId]            INT            IDENTITY (1, 1) NOT NULL,
    [Title]                 VARCHAR (500)  NULL,
    [Content]               TEXT           NULL,
    [AttachedFileUrl]       VARCHAR (200)  NULL,
    [IsCommon]              BIT            NULL,
    [OrganizationId]        INT            NULL,
    [CreatedBy]             INT            NOT NULL,
    [CreatedOn]             DATETIME2 (7)  NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            NOT NULL,
    [IsDeleted]             BIT            NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_EducationContents] PRIMARY KEY CLUSTERED ([EContentId] ASC)
);

