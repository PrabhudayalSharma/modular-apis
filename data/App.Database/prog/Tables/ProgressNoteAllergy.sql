CREATE TABLE [prog].[ProgressNoteAllergy] (
    [ProgressNoteAllergyId] INT            IDENTITY (1, 1) NOT NULL,
    [AssessmentId]          INT            NULL,
    [AllergyName]           VARCHAR (200)  NOT NULL,
    [AllergyReactionId]     INT            NOT NULL,
    [statusId]              INT            NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_ProgressNoteAllergy_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_ProgressNoteAllergy_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_ProgressNoteAllergy_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_ProgressNoteAllergy_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [ClientId]              INT            NULL,
    CONSTRAINT [PK_ProgressNoteAllergy] PRIMARY KEY CLUSTERED ([ProgressNoteAllergyId] ASC)
);







