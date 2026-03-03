CREATE TABLE [pat].[MoodStabilizersAntipsychotics] (
    [MoodStabilizersAntipsychoticsId]        INT            IDENTITY (1, 1) NOT NULL,
    [PreviousPsychotropicMedicationMasterId] INT            NOT NULL,
    [Abilify]                                BIT            NOT NULL,
    [Caplyta]                                BIT            NOT NULL,
    [Clozaril]                               BIT            NOT NULL,
    [Fanapt]                                 BIT            NOT NULL,
    [Geodon]                                 BIT            NOT NULL,
    [Haldol]                                 BIT            NOT NULL,
    [Invega]                                 BIT            NOT NULL,
    [Latuda]                                 BIT            NOT NULL,
    [Loxitane]                               BIT            NOT NULL,
    [Mellaril]                               BIT            NOT NULL,
    [Moban]                                  BIT            NOT NULL,
    [Navane]                                 BIT            NOT NULL,
    [Prolixin]                               BIT            NOT NULL,
    [Rexulti]                                BIT            NOT NULL,
    [Risperdal]                              BIT            NOT NULL,
    [Saphris]                                BIT            NOT NULL,
    [Seroquel]                               BIT            NOT NULL,
    [Stelazine]                              BIT            NOT NULL,
    [Thorazine]                              BIT            NOT NULL,
    [Trilafon]                               BIT            NOT NULL,
    [Vraylar]                                BIT            NOT NULL,
    [Zyprexa]                                BIT            NOT NULL,
    [CreatedBy]                              INT            CONSTRAINT [df_pat_MoodStabilizersAntipsychotics_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                              DATETIME2 (7)  CONSTRAINT [df_pat_MoodStabilizersAntipsychotics_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]                       NVARCHAR (MAX) NULL,
    [LastModifiedBy]                         INT            NULL,
    [LastModifiedOn]                         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]                  NVARCHAR (MAX) NULL,
    [IsActive]                               BIT            CONSTRAINT [df_pat_MoodStabilizersAntipsychotics_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                              BIT            CONSTRAINT [df_pat_MoodStabilizersAntipsychotics_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                              INT            NULL,
    [DeletedOn]                              DATETIME2 (7)  NULL,
    [DeletedIpAddress]                       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_MoodStabilizersAntipsychotics] PRIMARY KEY CLUSTERED ([MoodStabilizersAntipsychoticsId] ASC),
    CONSTRAINT [FK_MoodStabilizersAntipsychotics_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId] FOREIGN KEY ([PreviousPsychotropicMedicationMasterId]) REFERENCES [pat].[PreviousPsychotropicMedicationMaster] ([PreviousPsychotropicMedicationMasterId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_MoodStabilizersAntipsychotics_PreviousPsychotropicMedicationMasterId]
    ON [pat].[MoodStabilizersAntipsychotics]([PreviousPsychotropicMedicationMasterId] ASC);

