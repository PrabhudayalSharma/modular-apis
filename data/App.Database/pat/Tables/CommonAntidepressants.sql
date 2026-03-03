CREATE TABLE [pat].[CommonAntidepressants] (
    [CommonAntidepressantsId]                INT            IDENTITY (1, 1) NOT NULL,
    [PreviousPsychotropicMedicationMasterId] INT            NOT NULL,
    [Celexa]                                 BIT            NOT NULL,
    [Cymbalta]                               BIT            NOT NULL,
    [Effexor]                                BIT            NOT NULL,
    [Fetzima]                                BIT            NOT NULL,
    [Lexapro]                                BIT            NOT NULL,
    [Luvox]                                  BIT            NOT NULL,
    [Paxil]                                  BIT            NOT NULL,
    [Pristiq]                                BIT            NOT NULL,
    [Prozac]                                 BIT            NOT NULL,
    [Remeron]                                BIT            NOT NULL,
    [Serzone]                                BIT            NOT NULL,
    [Trintellix]                             BIT            NOT NULL,
    [Viibryd]                                BIT            NOT NULL,
    [Wellbutrin]                             BIT            NOT NULL,
    [Zoloft]                                 BIT            NOT NULL,
    [CreatedBy]                              INT            CONSTRAINT [df_pat_CommonAntidepressants_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                              DATETIME2 (7)  CONSTRAINT [df_pat_CommonAntidepressants_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]                       NVARCHAR (MAX) NULL,
    [LastModifiedBy]                         INT            NULL,
    [LastModifiedOn]                         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]                  NVARCHAR (MAX) NULL,
    [IsActive]                               BIT            CONSTRAINT [df_pat_CommonAntidepressants_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                              BIT            CONSTRAINT [df_pat_CommonAntidepressants_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                              INT            NULL,
    [DeletedOn]                              DATETIME2 (7)  NULL,
    [DeletedIpAddress]                       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_CommonAntidepressants] PRIMARY KEY CLUSTERED ([CommonAntidepressantsId] ASC),
    CONSTRAINT [FK_CommonAntidepressants_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId] FOREIGN KEY ([PreviousPsychotropicMedicationMasterId]) REFERENCES [pat].[PreviousPsychotropicMedicationMaster] ([PreviousPsychotropicMedicationMasterId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_CommonAntidepressants_PreviousPsychotropicMedicationMasterId]
    ON [pat].[CommonAntidepressants]([PreviousPsychotropicMedicationMasterId] ASC);

