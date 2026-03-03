CREATE TABLE [pat].[MedicalHistory] (
    [MedicalHistoryId]          INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                  INT            NOT NULL,
    [MedicalCondition]          NVARCHAR (MAX) NULL,
    [PastSurgeries]             NVARCHAR (MAX) NULL,
    [CurrentMedication]         NVARCHAR (MAX) NULL,
    [MediciationAllergies]      NVARCHAR (MAX) NULL,
    [PrimaryCareProvider]       NVARCHAR (MAX) NULL,
    [IsContactThem]             BIT            NOT NULL,
    [PCPPhoneNumber]            NVARCHAR (MAX) NULL,
    [Pregnant]                  INT            NULL,
    [Breastfeeding]             INT            NULL,
    [CreatedBy]                 INT            CONSTRAINT [df_pat_MedicalHistory_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                 DATETIME2 (7)  CONSTRAINT [df_pat_MedicalHistory_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]          NVARCHAR (MAX) NULL,
    [LastModifiedBy]            INT            NULL,
    [LastModifiedOn]            DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]     NVARCHAR (MAX) NULL,
    [IsActive]                  BIT            CONSTRAINT [df_pat_MedicalHistory_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                 BIT            CONSTRAINT [df_pat_MedicalHistory_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                 INT            NULL,
    [DeletedOn]                 DATETIME2 (7)  NULL,
    [DeletedIpAddress]          NVARCHAR (MAX) NULL,
    [NarrativeSummary]          NVARCHAR (MAX) NULL,
    [OTCsSupplemets]            NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [OtherTreatingSpecialities] NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [ResolvedDiagnosis]         NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [ProgressNoteId]            INT            NULL,
    CONSTRAINT [PK_MedicalHistory] PRIMARY KEY CLUSTERED ([MedicalHistoryId] ASC),
    CONSTRAINT [FK_MedicalHistory_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_MedicalHistory_ClientId]
    ON [pat].[MedicalHistory]([ClientId] ASC);

