CREATE TABLE [pat].[GuardianDetails] (
    [GuardianId]            INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]              INT            NULL,
    [LastName]              NVARCHAR (MAX) NOT NULL,
    [FirstName]             NVARCHAR (MAX) NOT NULL,
    [MiddleInitail]         NVARCHAR (MAX) NOT NULL,
    [Suffix]                INT            NULL,
    [DOB]                   NVARCHAR (MAX) NULL,
    [RelationshipId]        INT            NULL,
    [Phones]                NVARCHAR (MAX) NOT NULL,
    [Email]                 NVARCHAR (MAX) NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_pat_GuardianDetails_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_pat_GuardianDetails_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_pat_GuardianDetails_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_pat_GuardianDetails_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [Address]               NVARCHAR (MAX) NULL,
    [AptOrUnit]             NVARCHAR (MAX) NULL,
    [City]                  NVARCHAR (MAX) NULL,
    [SecondaryPhone]        NVARCHAR (MAX) NULL,
    [StateId]               INT            NULL,
    [ZipCode]               NVARCHAR (MAX) NULL,
    [VersionId]             INT            NULL,
    [Guid]                  NVARCHAR (100) NULL,
    CONSTRAINT [PK_GuardianDetails] PRIMARY KEY CLUSTERED ([GuardianId] ASC),
    CONSTRAINT [FK_GuardianDetails_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId])
);




GO
CREATE NONCLUSTERED INDEX [IX_GuardianDetails_ClientId]
    ON [pat].[GuardianDetails]([ClientId] ASC);

