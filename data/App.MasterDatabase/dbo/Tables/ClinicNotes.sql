CREATE TABLE [dbo].[ClinicNotes] (
    [ClinicNotesId]         INT            IDENTITY (1, 1) NOT NULL,
    [SuperAdminLoginId]     INT            NOT NULL,
    [OrganizationId]        INT            NOT NULL,
    [ClinicNotestTitle]     NVARCHAR (MAX) NOT NULL,
    [ClinicNotestDetails]   NVARCHAR (MAX) NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_dbo_ClinicNotes_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_dbo_ClinicNotes_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_dbo_ClinicNotes_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_dbo_ClinicNotes_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ClinicNotes] PRIMARY KEY CLUSTERED ([ClinicNotesId] ASC),
    CONSTRAINT [FK_ClinicNotes_Organizations] FOREIGN KEY ([OrganizationId]) REFERENCES [dbo].[Organizations] ([OrganizationId])
);





