CREATE TABLE [pat].[CognitiveEnhancers] (
    [CognitiveEnhancersId]                   INT            IDENTITY (1, 1) NOT NULL,
    [PreviousPsychotropicMedicationMasterId] INT            NOT NULL,
    [Aricept]                                BIT            NOT NULL,
    [Axona]                                  BIT            NOT NULL,
    [Exelon]                                 BIT            NOT NULL,
    [Namenda]                                BIT            NOT NULL,
    [Razadyne]                               BIT            NOT NULL,
    [CreatedBy]                              INT            CONSTRAINT [df_pat_CognitiveEnhancers_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                              DATETIME2 (7)  CONSTRAINT [df_pat_CognitiveEnhancers_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]                       NVARCHAR (MAX) NULL,
    [LastModifiedBy]                         INT            NULL,
    [LastModifiedOn]                         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]                  NVARCHAR (MAX) NULL,
    [IsActive]                               BIT            CONSTRAINT [df_pat_CognitiveEnhancers_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                              BIT            CONSTRAINT [df_pat_CognitiveEnhancers_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                              INT            NULL,
    [DeletedOn]                              DATETIME2 (7)  NULL,
    [DeletedIpAddress]                       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_CognitiveEnhancers] PRIMARY KEY CLUSTERED ([CognitiveEnhancersId] ASC),
    CONSTRAINT [FK_CognitiveEnhancers_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId] FOREIGN KEY ([PreviousPsychotropicMedicationMasterId]) REFERENCES [pat].[PreviousPsychotropicMedicationMaster] ([PreviousPsychotropicMedicationMasterId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_CognitiveEnhancers_PreviousPsychotropicMedicationMasterId]
    ON [pat].[CognitiveEnhancers]([PreviousPsychotropicMedicationMasterId] ASC);

