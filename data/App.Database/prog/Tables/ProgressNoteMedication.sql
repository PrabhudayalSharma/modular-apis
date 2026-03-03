CREATE TABLE [prog].[ProgressNoteMedication] (
    [ProgressNoteMedicationId] INT            IDENTITY (1, 1) NOT NULL,
    [AssessmentId]             INT            NULL,
    [MedicineName]             VARCHAR (50)   NOT NULL,
    [MedicineStrength]         VARCHAR (50)   NOT NULL,
    [Directions]               VARCHAR (50)   NOT NULL,
    [LastOrderDate]            DATETIME2 (7)  NOT NULL,
    [Quantity]                 INT            NOT NULL,
    [Refills]                  INT            NOT NULL,
    [StatusId]                 INT            NOT NULL,
    [PharmacyId]               INT            NULL,
    [CreatedBy]                INT            CONSTRAINT [df_prog_ProgressNoteMedication_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                DATETIME2 (7)  CONSTRAINT [df_prog_ProgressNoteMedication_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]         NVARCHAR (MAX) NULL,
    [LastModifiedBy]           INT            NULL,
    [LastModifiedOn]           DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]    NVARCHAR (MAX) NULL,
    [IsActive]                 BIT            CONSTRAINT [df_prog_ProgressNoteMedication_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                BIT            CONSTRAINT [df_prog_ProgressNoteMedication_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                INT            NULL,
    [DeletedOn]                DATETIME2 (7)  NULL,
    [DeletedIpAddress]         NVARCHAR (MAX) NULL,
    [ClientId]                 INT            NULL,
    CONSTRAINT [PK_ProgressNoteMedication] PRIMARY KEY CLUSTERED ([ProgressNoteMedicationId] ASC)
);





