CREATE TABLE [prog].[ProgressNoteAddendum] (
    [AddendumId]            INT            IDENTITY (1, 1) NOT NULL,
    [Description]           NVARCHAR (MAX) NULL,
    [ProgressNotesId]       INT            NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_ProgressNoteAddendum_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_ProgressNoteAddendum_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_ProgressNoteAddendum_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_ProgressNoteAddendum_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [SignatureData]         VARCHAR (300)  NULL,
    [Status]                VARCHAR (20)   NULL,
    [SignOn]                DATETIME2 (7)  NULL,
    [SignByName]            VARCHAR (60)   NULL,
    [usertype]              VARCHAR (40)   NULL,
    CONSTRAINT [PK_ProgressNoteAddendum] PRIMARY KEY CLUSTERED ([AddendumId] ASC)
);



