CREATE TABLE [pat].[ReleaseOfInformationInfo] (
    [ReleaseOfInformationId] INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]               INT            NULL,
    [OrganizationId]         INT            NOT NULL,
    [ProviderId]             INT            NULL,
    [RelationshipId]         INT            NULL,
    [Name]                   NVARCHAR (MAX) NULL,
    [Address]                NVARCHAR (MAX) NULL,
    [Phone]                  NVARCHAR (MAX) NULL,
    [Fax]                    NVARCHAR (MAX) NULL,
    [Email]                  NVARCHAR (MAX) NULL,
    [IsAuthorize]            BIT            NULL,
    [Purpose]                NVARCHAR (MAX) NULL,
    [IsHealthInformation]    BIT            NULL,
    [IsRecords]              BIT            NULL,
    [HealthRecords]          NVARCHAR (MAX) NULL,
    [IsDateOfAuthorization]  BIT            NULL,
    [DateOfAuthorization]    DATETIME2 (7)  NULL,
    [IsLLCFulfills]          BIT            NULL,
    [IsEventOccurs]          BIT            NULL,
    [Event]                  NVARCHAR (MAX) NULL,
    [PatientSignature]       NVARCHAR (MAX) NULL,
    [WitnessSignature]       NVARCHAR (MAX) NULL,
    [Date]                   DATETIME2 (7)  NULL,
    [IsComplete]             BIT            NOT NULL,
    [CreatedBy]              INT            CONSTRAINT [df_pat_ReleaseOfInformationInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]              DATETIME2 (7)  CONSTRAINT [df_pat_ReleaseOfInformationInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]       NVARCHAR (MAX) NULL,
    [LastModifiedBy]         INT            NULL,
    [LastModifiedOn]         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]  NVARCHAR (MAX) NULL,
    [IsActive]               BIT            CONSTRAINT [df_pat_ReleaseOfInformationInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]              BIT            CONSTRAINT [df_pat_ReleaseOfInformationInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]              INT            NULL,
    [DeletedOn]              DATETIME2 (7)  NULL,
    [DeletedIpAddress]       NVARCHAR (MAX) NULL,
    [Notes]                  NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ReleaseOfInformationInfo] PRIMARY KEY CLUSTERED ([ReleaseOfInformationId] ASC),
    CONSTRAINT [FK_ReleaseOfInformationInfo_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId])
);








GO
CREATE NONCLUSTERED INDEX [IX_ReleaseOfInformationInfo_ClientId]
    ON [pat].[ReleaseOfInformationInfo]([ClientId] ASC);

