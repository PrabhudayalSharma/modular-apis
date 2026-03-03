CREATE TABLE [prog].[SuicideAndPrevention] (
    [SuicideAndPreventionId] INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]               INT            NOT NULL,
    [SectionCode]            VARCHAR (50)   NOT NULL,
    [SectionData]            VARCHAR (MAX)  NULL,
    [CreatedBy]              INT            CONSTRAINT [df_prog_SuicideAndPrevention_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]              DATETIME2 (7)  CONSTRAINT [df_prog_SuicideAndPrevention_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]       NVARCHAR (MAX) NULL,
    [LastModifiedBy]         INT            NULL,
    [LastModifiedOn]         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]  NVARCHAR (MAX) NULL,
    [IsActive]               BIT            CONSTRAINT [df_prog_SuicideAndPrevention_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]              BIT            CONSTRAINT [df_prog_SuicideAndPrevention_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]              INT            NULL,
    [DeletedOn]              DATETIME2 (7)  NULL,
    [DeletedIpAddress]       NVARCHAR (MAX) NULL,
    [ProgressNotesId]        INT            DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_SuicideAndPrevention] PRIMARY KEY CLUSTERED ([SuicideAndPreventionId] ASC),
    CONSTRAINT [FK_SuicideAndPrevention_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_SuicideAndPrevention_ClientId]
    ON [prog].[SuicideAndPrevention]([ClientId] ASC);

