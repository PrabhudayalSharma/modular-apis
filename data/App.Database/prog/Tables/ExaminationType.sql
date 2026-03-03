CREATE TABLE [prog].[ExaminationType] (
    [ExaminationTypeId]         INT            IDENTITY (1, 1) NOT NULL,
    [MentalStatusExaminationId] INT            NOT NULL,
    [MentalTypeName]            VARCHAR (50)   NOT NULL,
    [CreatedBy]                 INT            CONSTRAINT [df_prog_ExaminationType_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                 DATETIME2 (7)  CONSTRAINT [df_prog_ExaminationType_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]          NVARCHAR (MAX) NULL,
    [LastModifiedBy]            INT            NULL,
    [LastModifiedOn]            DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]     NVARCHAR (MAX) NULL,
    [IsActive]                  BIT            CONSTRAINT [df_prog_ExaminationType_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                 BIT            CONSTRAINT [df_prog_ExaminationType_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                 INT            NULL,
    [DeletedOn]                 DATETIME2 (7)  NULL,
    [DeletedIpAddress]          NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ExaminationType] PRIMARY KEY CLUSTERED ([ExaminationTypeId] ASC),
    CONSTRAINT [FK_ExaminationType_MentalStatusExamination_MentalStatusExaminationId] FOREIGN KEY ([MentalStatusExaminationId]) REFERENCES [prog].[MentalStatusExamination] ([MentalStatusExaminationId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_ExaminationType_MentalStatusExaminationId]
    ON [prog].[ExaminationType]([MentalStatusExaminationId] ASC);

