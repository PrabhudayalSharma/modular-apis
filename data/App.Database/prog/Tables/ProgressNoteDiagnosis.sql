CREATE TABLE [prog].[ProgressNoteDiagnosis] (
    [ProgressNoteDiagnosisId] INT            IDENTITY (1, 1) NOT NULL,
    [AssessmentId]            INT            NULL,
    [DiagnosisDate]           DATETIME2 (7)  NOT NULL,
    [DiagnosisCode]           NVARCHAR (MAX) NULL,
    [Diagnosis]               NVARCHAR (MAX) NULL,
    [BillingOrder]            INT            NOT NULL,
    [Status]                  INT            NULL,
    [Disease]                 INT            NULL,
    [Plan]                    NVARCHAR (MAX) NULL,
    [CreatedBy]               INT            CONSTRAINT [df_prog_ProgressNoteDiagnosis_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]               DATETIME2 (7)  CONSTRAINT [df_prog_ProgressNoteDiagnosis_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]        NVARCHAR (MAX) NULL,
    [LastModifiedBy]          INT            NULL,
    [LastModifiedOn]          DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]   NVARCHAR (MAX) NULL,
    [IsActive]                BIT            CONSTRAINT [df_prog_ProgressNoteDiagnosis_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]               BIT            CONSTRAINT [df_prog_ProgressNoteDiagnosis_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]               INT            NULL,
    [DeletedOn]               DATETIME2 (7)  NULL,
    [DeletedIpAddress]        NVARCHAR (MAX) NULL,
    [ProviderId]              INT            NULL,
    [ClientId]                INT            NULL,
    CONSTRAINT [PK_ProgressNoteDiagnosis] PRIMARY KEY CLUSTERED ([ProgressNoteDiagnosisId] ASC)
);







