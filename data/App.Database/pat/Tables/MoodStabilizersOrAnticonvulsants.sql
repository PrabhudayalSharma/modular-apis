CREATE TABLE [pat].[MoodStabilizersOrAnticonvulsants] (
    [MoodStabilizersOrAnticonvulsantsId]     INT            IDENTITY (1, 1) NOT NULL,
    [PreviousPsychotropicMedicationMasterId] INT            NOT NULL,
    [Depakote]                               BIT            NOT NULL,
    [Lamictal]                               BIT            NOT NULL,
    [Lithium]                                BIT            NOT NULL,
    [Neurontin]                              BIT            NOT NULL,
    [Topamax]                                BIT            NOT NULL,
    [Trileptal]                              BIT            NOT NULL,
    [CreatedBy]                              INT            CONSTRAINT [df_pat_MoodStabilizersOrAnticonvulsants_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedIpAddress]                       NVARCHAR (MAX) NULL,
    [CreatedOn]                              DATETIME2 (7)  CONSTRAINT [df_pat_MoodStabilizersOrAnticonvulsants_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [DeletedBy]                              INT            NULL,
    [DeletedIpAddress]                       NVARCHAR (MAX) NULL,
    [DeletedOn]                              DATETIME2 (7)  NULL,
    [IsActive]                               BIT            CONSTRAINT [df_pat_MoodStabilizersOrAnticonvulsants_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                              BIT            CONSTRAINT [df_pat_MoodStabilizersOrAnticonvulsants_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]                         INT            NULL,
    [LastModifiedIpAddress]                  NVARCHAR (MAX) NULL,
    [LastModifiedOn]                         DATETIME2 (7)  NULL,
    CONSTRAINT [PK_MoodStabilizersOrAnticonvulsants] PRIMARY KEY CLUSTERED ([MoodStabilizersOrAnticonvulsantsId] ASC),
    CONSTRAINT [FK_MoodStabilizersOrAnticonvulsants_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId] FOREIGN KEY ([PreviousPsychotropicMedicationMasterId]) REFERENCES [pat].[PreviousPsychotropicMedicationMaster] ([PreviousPsychotropicMedicationMasterId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_MoodStabilizersOrAnticonvulsants_PreviousPsychotropicMedicationMasterId]
    ON [pat].[MoodStabilizersOrAnticonvulsants]([PreviousPsychotropicMedicationMasterId] ASC);

