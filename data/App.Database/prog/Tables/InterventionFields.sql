CREATE TABLE [prog].[InterventionFields] (
    [InterventionFieldId]   INT            IDENTITY (1, 1) NOT NULL,
    [FieldName]             VARCHAR (50)   NULL,
    [FieldCode]             VARCHAR (50)   NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_InterventionFields_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_InterventionFields_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_InterventionFields_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_InterventionFields_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_InterventionFields] PRIMARY KEY CLUSTERED ([InterventionFieldId] ASC)
);



