CREATE TABLE [prog].[ReviewOfSystems] (
    [ReviewOfSystemsId]     INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]              INT            NOT NULL,
    [SectionCode]           VARCHAR (50)   NOT NULL,
    [SectionData]           VARCHAR (MAX)  NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_ReviewOfSystems_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_ReviewOfSystems_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_ReviewOfSystems_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_ReviewOfSystems_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [ProgressNotesId]       INT            DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_ReviewOfSystems] PRIMARY KEY CLUSTERED ([ReviewOfSystemsId] ASC),
    CONSTRAINT [FK_ReviewOfSystems_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_ReviewOfSystems_ClientId]
    ON [prog].[ReviewOfSystems]([ClientId] ASC);

