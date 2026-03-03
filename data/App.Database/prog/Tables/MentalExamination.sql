CREATE TABLE [prog].[MentalExamination] (
    [MentalExaminationId]   INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]              INT            NOT NULL,
    [SectionCode]           VARCHAR (100)  NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_MentalExamination_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_MentalExamination_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_MentalExamination_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_MentalExamination_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [SectionData]           VARCHAR (MAX)  NULL,
    [WLN]                   VARCHAR (100)  NULL,
    [ProgressNotesId]       INT            DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_MentalExamination] PRIMARY KEY CLUSTERED ([MentalExaminationId] ASC),
    CONSTRAINT [FK_MentalExamination_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_MentalExamination_ClientId]
    ON [prog].[MentalExamination]([ClientId] ASC);

