CREATE TABLE [prog].[MentalType] (
    [MentalTypeId]          INT            IDENTITY (1, 1) NOT NULL,
    [ExaminationTypeId]     INT            NULL,
    [Name]                  VARCHAR (50)   NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_MentalType_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_MentalType_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_MentalType_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_MentalType_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_MentalType] PRIMARY KEY CLUSTERED ([MentalTypeId] ASC),
    CONSTRAINT [FK_MentalType_ExaminationType_ExaminationTypeId] FOREIGN KEY ([ExaminationTypeId]) REFERENCES [prog].[ExaminationType] ([ExaminationTypeId])
);






GO
CREATE NONCLUSTERED INDEX [IX_MentalType_ExaminationTypeId]
    ON [prog].[MentalType]([ExaminationTypeId] ASC);

