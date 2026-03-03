CREATE TABLE [org].[ScreeningToolAnswers] (
    [ScreeningToolAnswerId] INT            IDENTITY (1, 1) NOT NULL,
    [QuestionId]            INT            NOT NULL,
    [ClientId]              INT            NOT NULL,
    [OrganizationId]        INT            NOT NULL,
    [Answer]                INT            NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_org_ScreeningToolAnswers_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_org_ScreeningToolAnswers_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_org_ScreeningToolAnswers_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_org_ScreeningToolAnswers_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [Version]               INT            DEFAULT ((0)) NOT NULL,
    [TypeId]                INT            DEFAULT ((0)) NOT NULL,
    [ScreeningToolId]       INT            DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_ScreeningToolAnswers] PRIMARY KEY CLUSTERED ([ScreeningToolAnswerId] ASC),
    CONSTRAINT [FK_ScreeningToolAnswers_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_ScreeningToolAnswers_ClientId]
    ON [org].[ScreeningToolAnswers]([ClientId] ASC);

