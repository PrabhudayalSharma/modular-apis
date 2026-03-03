CREATE TABLE [pat].[Others] (
    [OtherPreviousPsychotropicMedicationId]  INT            IDENTITY (1, 1) NOT NULL,
    [PreviousPsychotropicMedicationMasterId] INT            NOT NULL,
    [OtherOne]                               NVARCHAR (MAX) NULL,
    [OtherTwo]                               NVARCHAR (MAX) NULL,
    [OtherThree]                             NVARCHAR (MAX) NULL,
    [CreatedBy]                              INT            CONSTRAINT [df_pat_Others_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                              DATETIME2 (7)  CONSTRAINT [df_pat_Others_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]                       NVARCHAR (MAX) NULL,
    [LastModifiedBy]                         INT            NULL,
    [LastModifiedOn]                         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]                  NVARCHAR (MAX) NULL,
    [IsActive]                               BIT            CONSTRAINT [df_pat_Others_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                              BIT            CONSTRAINT [df_pat_Others_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                              INT            NULL,
    [DeletedOn]                              DATETIME2 (7)  NULL,
    [DeletedIpAddress]                       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_Others] PRIMARY KEY CLUSTERED ([OtherPreviousPsychotropicMedicationId] ASC),
    CONSTRAINT [FK_Others_PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId] FOREIGN KEY ([PreviousPsychotropicMedicationMasterId]) REFERENCES [pat].[PreviousPsychotropicMedicationMaster] ([PreviousPsychotropicMedicationMasterId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_Others_PreviousPsychotropicMedicationMasterId]
    ON [pat].[Others]([PreviousPsychotropicMedicationMasterId] ASC);

