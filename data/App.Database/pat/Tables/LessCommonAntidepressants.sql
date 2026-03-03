CREATE TABLE [pat].[LessCommonAntidepressants] (
    [LessCommonAntidepressantsId]            INT            IDENTITY (1, 1) NOT NULL,
    [PreviousPsychotropicMedicationMasterId] INT            NOT NULL,
    [Anafranil]                              BIT            NOT NULL,
    [Elavil]                                 BIT            NOT NULL,
    [Emsam]                                  BIT            NOT NULL,
    [Ludiomil]                               BIT            NOT NULL,
    [Marpan]                                 BIT            NOT NULL,
    [Nardi]                                  BIT            NOT NULL,
    [Norpramin]                              BIT            NOT NULL,
    [Pamelor]                                BIT            NOT NULL,
    [Parnate]                                BIT            NOT NULL,
    [Spravato]                               BIT            NOT NULL,
    [Sinequan]                               BIT            NOT NULL,
    [Tofranil]                               BIT            NOT NULL,
    [CreatedBy]                              INT            CONSTRAINT [df_pat_LessCommonAntidepressants_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                              DATETIME2 (7)  CONSTRAINT [df_pat_LessCommonAntidepressants_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]                       NVARCHAR (MAX) NULL,
    [LastModifiedBy]                         INT            NULL,
    [LastModifiedOn]                         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]                  NVARCHAR (MAX) NULL,
    [IsActive]                               BIT            CONSTRAINT [df_pat_LessCommonAntidepressants_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                              BIT            CONSTRAINT [df_pat_LessCommonAntidepressants_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                              INT            NULL,
    [DeletedOn]                              DATETIME2 (7)  NULL,
    [DeletedIpAddress]                       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_LessCommonAntidepressants] PRIMARY KEY CLUSTERED ([LessCommonAntidepressantsId] ASC),
    CONSTRAINT [FK_LessCommonAntidepressants_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId] FOREIGN KEY ([PreviousPsychotropicMedicationMasterId]) REFERENCES [pat].[PreviousPsychotropicMedicationMaster] ([PreviousPsychotropicMedicationMasterId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_LessCommonAntidepressants_PreviousPsychotropicMedicationMasterId]
    ON [pat].[LessCommonAntidepressants]([PreviousPsychotropicMedicationMasterId] ASC);

