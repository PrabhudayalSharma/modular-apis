CREATE TABLE [pat].[Sedatives] (
    [SedativesId]                            INT            IDENTITY (1, 1) NOT NULL,
    [PreviousPsychotropicMedicationMasterId] INT            NOT NULL,
    [Ambien]                                 BIT            NOT NULL,
    [Belsomra]                               BIT            NOT NULL,
    [Dayvigo]                                BIT            NOT NULL,
    [Desyrel]                                BIT            NOT NULL,
    [Lunesta]                                BIT            NOT NULL,
    [Quviviq]                                BIT            NOT NULL,
    [Restoril]                               BIT            NOT NULL,
    [Rozerem]                                BIT            NOT NULL,
    [Sonata]                                 BIT            NOT NULL,
    [CreatedBy]                              INT            CONSTRAINT [df_pat_Sedatives_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                              DATETIME2 (7)  CONSTRAINT [df_pat_Sedatives_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]                       NVARCHAR (MAX) NULL,
    [LastModifiedBy]                         INT            NULL,
    [LastModifiedOn]                         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]                  NVARCHAR (MAX) NULL,
    [IsActive]                               BIT            CONSTRAINT [df_pat_Sedatives_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                              BIT            CONSTRAINT [df_pat_Sedatives_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                              INT            NULL,
    [DeletedOn]                              DATETIME2 (7)  NULL,
    [DeletedIpAddress]                       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_Sedatives] PRIMARY KEY CLUSTERED ([SedativesId] ASC),
    CONSTRAINT [FK_Sedatives_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId] FOREIGN KEY ([PreviousPsychotropicMedicationMasterId]) REFERENCES [pat].[PreviousPsychotropicMedicationMaster] ([PreviousPsychotropicMedicationMasterId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_Sedatives_PreviousPsychotropicMedicationMasterId]
    ON [pat].[Sedatives]([PreviousPsychotropicMedicationMasterId] ASC);

