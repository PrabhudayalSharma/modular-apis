CREATE TABLE [pat].[MedicationOrAssistedTreatments] (
    [MedicationOrAssistedTreatmentsId]       INT            IDENTITY (1, 1) NOT NULL,
    [PreviousPsychotropicMedicationMasterId] INT            NOT NULL,
    [Antabuse]                               BIT            NOT NULL,
    [Campral]                                BIT            NOT NULL,
    [Chantix]                                BIT            NOT NULL,
    [SuboxoneOrSubutex]                      BIT            NOT NULL,
    [Methadose]                              BIT            NOT NULL,
    [VivitrolOrRevia]                        BIT            NOT NULL,
    [CreatedBy]                              INT            CONSTRAINT [df_pat_MedicationOrAssistedTreatments_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                              DATETIME2 (7)  CONSTRAINT [df_pat_MedicationOrAssistedTreatments_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]                       NVARCHAR (MAX) NULL,
    [LastModifiedBy]                         INT            NULL,
    [LastModifiedOn]                         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]                  NVARCHAR (MAX) NULL,
    [IsActive]                               BIT            CONSTRAINT [df_pat_MedicationOrAssistedTreatments_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                              BIT            CONSTRAINT [df_pat_MedicationOrAssistedTreatments_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                              INT            NULL,
    [DeletedOn]                              DATETIME2 (7)  NULL,
    [DeletedIpAddress]                       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_MedicationOrAssistedTreatments] PRIMARY KEY CLUSTERED ([MedicationOrAssistedTreatmentsId] ASC),
    CONSTRAINT [FK_MedicationOrAssistedTreatments_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId] FOREIGN KEY ([PreviousPsychotropicMedicationMasterId]) REFERENCES [pat].[PreviousPsychotropicMedicationMaster] ([PreviousPsychotropicMedicationMasterId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_MedicationOrAssistedTreatments_PreviousPsychotropicMedicationMasterId]
    ON [pat].[MedicationOrAssistedTreatments]([PreviousPsychotropicMedicationMasterId] ASC);

