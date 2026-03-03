CREATE TABLE [prog].[Psychotherapy] (
    [PsychotherapyId]       INT            IDENTITY (1, 1) NOT NULL,
    [MasterPsychotherapyId] INT            NOT NULL,
    [MasterModalityId]      INT            NOT NULL,
    [Goal]                  VARCHAR (100)  NULL,
    [Focus]                 VARCHAR (100)  NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_Psychotherapy_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_Psychotherapy_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_Psychotherapy_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_Psychotherapy_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [ClientId]              INT            DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_Psychotherapy] PRIMARY KEY CLUSTERED ([PsychotherapyId] ASC),
    CONSTRAINT [FK_Psychotherapy_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_Psychotherapy_ClientId]
    ON [prog].[Psychotherapy]([ClientId] ASC);

