CREATE TABLE [prog].[Assessment] (
    [AssessmentId]             INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                 INT            NOT NULL,
    [DiagnosisNarative]        VARCHAR (MAX)  NULL,
    [IsknownAllergies]         BIT            NULL,
    [IsPsychotropicMedication] BIT            NULL,
    [CreatedBy]                INT            CONSTRAINT [df_prog_Assessment_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                DATETIME2 (7)  CONSTRAINT [df_prog_Assessment_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]         NVARCHAR (MAX) NULL,
    [LastModifiedBy]           INT            NULL,
    [LastModifiedOn]           DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]    NVARCHAR (MAX) NULL,
    [IsActive]                 BIT            CONSTRAINT [df_prog_Assessment_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                BIT            CONSTRAINT [df_prog_Assessment_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                INT            NULL,
    [DeletedOn]                DATETIME2 (7)  NULL,
    [DeletedIpAddress]         NVARCHAR (MAX) NULL,
    [MdNarrativeSummary]       NVARCHAR (MAX) NULL,
    [ProgressNotesId]          INT            DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_Assessment] PRIMARY KEY CLUSTERED ([AssessmentId] ASC),
    CONSTRAINT [FK_Assessment_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_Assessment_ClientId]
    ON [prog].[Assessment]([ClientId] ASC);

