CREATE TABLE [prog].[Interventions] (
    [InterventionsId]       INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]              INT            NOT NULL,
    [InterventionData]      VARCHAR (MAX)  NOT NULL,
    [NarrativeSummary]      NVARCHAR (MAX) NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_Interventions_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_Interventions_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_Interventions_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_Interventions_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [ProgressNotesId]       INT            DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_Interventions] PRIMARY KEY CLUSTERED ([InterventionsId] ASC)
);



