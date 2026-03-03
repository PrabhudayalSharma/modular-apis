CREATE TABLE [dbo].[OrganizationRequest] (
    [RequestID]                INT             IDENTITY (1, 1) NOT NULL,
    [OrganizationName]         NVARCHAR (100)  NULL,
    [Address1]                 NVARCHAR (200)  NULL,
    [Address2]                 NVARCHAR (200)  NULL,
    [ApartmentNumber]          NVARCHAR (20)   NULL,
    [City]                     NVARCHAR (100)  NULL,
    [CountryID]                INT             NULL,
    [StateID]                  INT             NULL,
    [Zip]                      NVARCHAR (20)   NULL,
    [Latitude]                 FLOAT (53)      NULL,
    [Longitude]                FLOAT (53)      NULL,
    [Description]              NVARCHAR (1000) NULL,
    [Email]                    NVARCHAR (250)  NULL,
    [Favicon]                  NVARCHAR (MAX)  NULL,
    [Phone]                    NVARCHAR (20)   NULL,
    [Fax]                      NVARCHAR (40)   NULL,
    [IsActive]                 BIT             CONSTRAINT [df_dbo_OrganizationRequest_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                BIT             CONSTRAINT [df_dbo_OrganizationRequest_IsDeleted] DEFAULT ((0)) NOT NULL,
    [Logo]                     NVARCHAR (MAX)  NULL,
    [ContactPersonFirstName]   NVARCHAR (50)   NULL,
    [ContactPersonLastName]    NVARCHAR (50)   NULL,
    [ContactPersonMiddleName]  NVARCHAR (50)   NULL,
    [ContactPersonPhoneNumber] NVARCHAR (15)   NULL,
    [RequestType]              VARCHAR (20)    NULL,
    [OrganizationId]           INT             NULL,
    [PlanId]                   INT             NULL,
    [ClientCount]              INT             NULL,
    [Status]                   VARCHAR (20)    NULL,
    [UpdatedBy]                INT             NULL,
    [UpdatedDate]              DATETIME2 (7)   NULL,
    [CreatedBy]                INT             CONSTRAINT [df_dbo_OrganizationRequest_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedDate]              DATETIME2 (7)   DEFAULT (getutcdate()) NULL,
    [DeletedBy]                INT             NULL,
    [DeletedDate]              DATETIME2 (7)   NULL,
    [CreatedOn]                DATETIME2 (7)   CONSTRAINT [df_dbo_OrganizationRequest_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]         NVARCHAR (MAX)  NULL,
    [DeletedIpAddress]         NVARCHAR (MAX)  NULL,
    [DeletedOn]                DATETIME2 (7)   NULL,
    [LastModifiedBy]           INT             NULL,
    [LastModifiedIpAddress]    NVARCHAR (MAX)  NULL,
    [LastModifiedOn]           DATETIME2 (7)   NULL,
    [UserTimeZone]             NVARCHAR (3)    NULL,
    CONSTRAINT [PK_OrganizationRequest] PRIMARY KEY CLUSTERED ([RequestID] ASC)
);







