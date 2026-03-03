CREATE TABLE [org].[ParentScreenChildMapping] (
    [MappingId]             INT            IDENTITY (1, 1) NOT NULL,
    [ParentNavigationLink]  VARCHAR (50)   NULL,
    [ChildNavigationLink]   VARCHAR (50)   NULL,
    [IsActive]              BIT            NOT NULL,
    [IsDeleted]             BIT            NOT NULL,
    [CreatedBy]             INT            NOT NULL,
    [CreatedOn]             DATETIME2 (7)  NOT NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [DeletedBy]             INT            NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    PRIMARY KEY CLUSTERED ([MappingId] ASC)
);



