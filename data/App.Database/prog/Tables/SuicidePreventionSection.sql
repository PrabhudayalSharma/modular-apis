CREATE TABLE [prog].[SuicidePreventionSection] (
    [SuicidePreventionSectionId] INT            IDENTITY (1, 1) NOT NULL,
    [SectionCode]                VARCHAR (50)   NOT NULL,
    [SectionName]                VARCHAR (50)   NOT NULL,
    [SectionFields]              VARCHAR (50)   DEFAULT ('') NOT NULL,
    [CreatedBy]                  INT            CONSTRAINT [df_prog_SuicidePreventionSection_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                  DATETIME2 (7)  CONSTRAINT [df_prog_SuicidePreventionSection_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]           NVARCHAR (MAX) NULL,
    [LastModifiedBy]             INT            NULL,
    [LastModifiedOn]             DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]      NVARCHAR (MAX) NULL,
    [IsActive]                   BIT            CONSTRAINT [df_prog_SuicidePreventionSection_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                  BIT            CONSTRAINT [df_prog_SuicidePreventionSection_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                  INT            NULL,
    [DeletedOn]                  DATETIME2 (7)  NULL,
    [DeletedIpAddress]           NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_SuicidePreventionSection] PRIMARY KEY CLUSTERED ([SuicidePreventionSectionId] ASC)
);



