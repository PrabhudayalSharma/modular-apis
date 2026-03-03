CREATE TABLE [prog].[Labs] (
    [LabsId]                INT            IDENTITY (1, 1) NOT NULL,
    [AssessmentId]          INT            NULL,
    [OrderDate]             DATETIME2 (7)  NOT NULL,
    [TestTypeId]            INT            NOT NULL,
    [LabName]               VARCHAR (50)   NOT NULL,
    [ProviderId]            INT            NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_Labs_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_Labs_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_Labs_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_Labs_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [ClientId]              INT            DEFAULT ((0)) NOT NULL,
    [IsOrderedToday]        BIT            NULL,
    CONSTRAINT [PK_Labs] PRIMARY KEY CLUSTERED ([LabsId] ASC),
    CONSTRAINT [FK_Labs_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_Labs_ClientId]
    ON [prog].[Labs]([ClientId] ASC);

