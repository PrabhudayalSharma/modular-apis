CREATE TABLE [pat].[TranquilizersOrAntiAnxietyAgents] (
    [TranquilizersOrAntiAnxietyAgentsId]     INT            IDENTITY (1, 1) NOT NULL,
    [PreviousPsychotropicMedicationMasterId] INT            NOT NULL,
    [Ativan]                                 BIT            NOT NULL,
    [Buspar]                                 BIT            NOT NULL,
    [Catapres]                               BIT            NOT NULL,
    [Halcion]                                BIT            NOT NULL,
    [Inderal]                                BIT            NOT NULL,
    [Klonopin]                               BIT            NOT NULL,
    [Librium]                                BIT            NOT NULL,
    [Serax]                                  BIT            NOT NULL,
    [Tenormin]                               BIT            NOT NULL,
    [Tranxene]                               BIT            NOT NULL,
    [Valium]                                 BIT            NOT NULL,
    [Vistaril]                               BIT            NOT NULL,
    [Xanax]                                  BIT            NOT NULL,
    [CreatedBy]                              INT            CONSTRAINT [df_pat_TranquilizersOrAntiAnxietyAgents_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                              DATETIME2 (7)  CONSTRAINT [df_pat_TranquilizersOrAntiAnxietyAgents_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]                       NVARCHAR (MAX) NULL,
    [LastModifiedBy]                         INT            NULL,
    [LastModifiedOn]                         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]                  NVARCHAR (MAX) NULL,
    [IsActive]                               BIT            CONSTRAINT [df_pat_TranquilizersOrAntiAnxietyAgents_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                              BIT            CONSTRAINT [df_pat_TranquilizersOrAntiAnxietyAgents_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                              INT            NULL,
    [DeletedOn]                              DATETIME2 (7)  NULL,
    [DeletedIpAddress]                       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_TranquilizersOrAntiAnxietyAgents] PRIMARY KEY CLUSTERED ([TranquilizersOrAntiAnxietyAgentsId] ASC),
    CONSTRAINT [FK_TranquilizersOrAntiAnxietyAgents_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId] FOREIGN KEY ([PreviousPsychotropicMedicationMasterId]) REFERENCES [pat].[PreviousPsychotropicMedicationMaster] ([PreviousPsychotropicMedicationMasterId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_TranquilizersOrAntiAnxietyAgents_PreviousPsychotropicMedicationMasterId]
    ON [pat].[TranquilizersOrAntiAnxietyAgents]([PreviousPsychotropicMedicationMasterId] ASC);

