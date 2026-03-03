CREATE TABLE [pat].[ADHDOrPsychostimulants] (
    [ADHDOrPsychostimulantsId]               INT            IDENTITY (1, 1) NOT NULL,
    [PreviousPsychotropicMedicationMasterId] INT            NOT NULL,
    [Adderall]                               BIT            NOT NULL,
    [ConcertaOrMetadate]                     BIT            NOT NULL,
    [Dexedrine]                              BIT            NOT NULL,
    [Focalin]                                BIT            NOT NULL,
    [IntunivOrTenex]                         BIT            NOT NULL,
    [Nuvigil]                                BIT            NOT NULL,
    [Provigil]                               BIT            NOT NULL,
    [Qelbree]                                BIT            NOT NULL,
    [Ritalin]                                BIT            NOT NULL,
    [Strattera]                              BIT            NOT NULL,
    [Vyvanse]                                BIT            NOT NULL,
    [CreatedBy]                              INT            CONSTRAINT [df_pat_ADHDOrPsychostimulants_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                              DATETIME2 (7)  CONSTRAINT [df_pat_ADHDOrPsychostimulants_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]                       NVARCHAR (MAX) NULL,
    [LastModifiedBy]                         INT            NULL,
    [LastModifiedOn]                         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]                  NVARCHAR (MAX) NULL,
    [IsActive]                               BIT            CONSTRAINT [df_pat_ADHDOrPsychostimulants_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                              BIT            CONSTRAINT [df_pat_ADHDOrPsychostimulants_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                              INT            NULL,
    [DeletedOn]                              DATETIME2 (7)  NULL,
    [DeletedIpAddress]                       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ADHDOrPsychostimulants] PRIMARY KEY CLUSTERED ([ADHDOrPsychostimulantsId] ASC),
    CONSTRAINT [FK_ADHDOrPsychostimulants_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId] FOREIGN KEY ([PreviousPsychotropicMedicationMasterId]) REFERENCES [pat].[PreviousPsychotropicMedicationMaster] ([PreviousPsychotropicMedicationMasterId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_ADHDOrPsychostimulants_PreviousPsychotropicMedicationMasterId]
    ON [pat].[ADHDOrPsychostimulants]([PreviousPsychotropicMedicationMasterId] ASC);

