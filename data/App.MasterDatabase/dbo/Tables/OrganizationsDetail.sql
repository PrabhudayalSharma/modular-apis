CREATE TABLE [dbo].[OrganizationsDetail] (
    [OrganizationsDetailId]     INT             IDENTITY (1, 1) NOT NULL,
    [OrganizationId]            INT             NOT NULL,
    [OrganizationName]          NVARCHAR (100)  NOT NULL,
    [OrganizationDetails]       NVARCHAR (1000) NOT NULL,
    [Email]                     NVARCHAR (100)  NOT NULL,
    [MobileNo]                  NVARCHAR (20)   NOT NULL,
    [Address]                   NVARCHAR (400)  NOT NULL,
    [ImagePath]                 NVARCHAR (200)  NULL,
    [ContactPersonFirstName]    NVARCHAR (100)  NOT NULL,
    [ContactPersonMiddleName]   NVARCHAR (100)  NOT NULL,
    [ContactPersonLastName]     NVARCHAR (100)  NOT NULL,
    [ContactPersonEmail]        NVARCHAR (100)  NULL,
    [ContactPersonMobileNo]     NVARCHAR (20)   NULL,
    [CountryId]                 INT             NULL,
    [StateId]                   INT             NULL,
    [City]                      NVARCHAR (100)  NULL,
    [DatabaseDetailId]          INT             NULL,
    [CreatedBy]                 INT             CONSTRAINT [df_dbo_OrganizationsDetail_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                 DATETIME2 (7)   CONSTRAINT [df_dbo_OrganizationsDetail_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]          NVARCHAR (MAX)  NULL,
    [LastModifiedBy]            INT             NULL,
    [LastModifiedOn]            DATETIME2 (7)   NULL,
    [LastModifiedIpAddress]     NVARCHAR (MAX)  NULL,
    [IsActive]                  BIT             CONSTRAINT [df_dbo_OrganizationsDetail_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                 BIT             CONSTRAINT [df_dbo_OrganizationsDetail_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                 INT             NULL,
    [DeletedOn]                 DATETIME2 (7)   NULL,
    [DeletedIpAddress]          NVARCHAR (MAX)  NULL,
    [ContactPersonSuffix]       INT             NULL,
    [OrganizationTypeId]        INT             DEFAULT ((0)) NOT NULL,
    [OrganizationAccountNumber] NVARCHAR (MAX)  DEFAULT (N'') NOT NULL,
    [VIP]                       BIT             DEFAULT (CONVERT([bit],(0))) NOT NULL,
    [ZipCode]                   INT             NULL,
    [ZipExtension]              INT             NULL,
    [OpeningTime]               NVARCHAR (MAX)  NULL,
    [Businessname]              NVARCHAR (100)  DEFAULT (NULL) NULL,
    CONSTRAINT [PK_OrganizationsDetail] PRIMARY KEY CLUSTERED ([OrganizationsDetailId] ASC),
    CONSTRAINT [FK_OrganizationsDetail_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [dbo].[Organizations] ([OrganizationId]) ON DELETE CASCADE
);







