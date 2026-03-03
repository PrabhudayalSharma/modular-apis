CREATE TABLE [prog].[FieldSetup] (
    [FieldSetupId]          INT            IDENTITY (1, 1) NOT NULL,
    [FieldCode]             VARCHAR (100)  NOT NULL,
    [FieldName]             VARCHAR (100)  NOT NULL,
    [DataType]              VARCHAR (50)   NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_FieldSetup_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_FieldSetup_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_FieldSetup_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_FieldSetup_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_FieldSetup] PRIMARY KEY CLUSTERED ([FieldSetupId] ASC)
);



