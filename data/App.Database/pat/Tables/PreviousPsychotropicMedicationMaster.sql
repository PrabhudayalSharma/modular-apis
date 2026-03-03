CREATE TABLE [pat].[PreviousPsychotropicMedicationMaster] (
    [PreviousPsychotropicMedicationMasterId] INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                               INT            NOT NULL,
    [CreatedBy]                              INT            CONSTRAINT [df_pat_PreviousPsychotropicMedicationMaster_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                              DATETIME2 (7)  CONSTRAINT [df_pat_PreviousPsychotropicMedicationMaster_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]                       NVARCHAR (MAX) NULL,
    [LastModifiedBy]                         INT            NULL,
    [LastModifiedOn]                         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]                  NVARCHAR (MAX) NULL,
    [IsActive]                               BIT            CONSTRAINT [df_pat_PreviousPsychotropicMedicationMaster_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                              BIT            CONSTRAINT [df_pat_PreviousPsychotropicMedicationMaster_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                              INT            NULL,
    [DeletedOn]                              DATETIME2 (7)  NULL,
    [DeletedIpAddress]                       NVARCHAR (MAX) NULL,
    [DeniesPsychotropicMedication]           BIT            NULL,
    CONSTRAINT [PK_PreviousPsychotropicMedicationMaster] PRIMARY KEY CLUSTERED ([PreviousPsychotropicMedicationMasterId] ASC),
    CONSTRAINT [FK_PreviousPsychotropicMedicationMaster_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_PreviousPsychotropicMedicationMaster_ClientId]
    ON [pat].[PreviousPsychotropicMedicationMaster]([ClientId] ASC);

