CREATE TABLE [prog].[MasterPsychotherapy] (
    [MasterPsychotherapyId] INT            IDENTITY (1, 1) NOT NULL,
    [Name]                  VARCHAR (100)  NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_MasterPsychotherapy_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_MasterPsychotherapy_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_MasterPsychotherapy_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_MasterPsychotherapy_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [OrganizationId]        INT            NULL,
    CONSTRAINT [PK_MasterPsychotherapy] PRIMARY KEY CLUSTERED ([MasterPsychotherapyId] ASC)
);



