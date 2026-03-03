CREATE TABLE [org].[ScreeningToolInfo] (
    [ScreeningToolId]       INT            IDENTITY (1, 1) NOT NULL,
    [TypeId]                INT            NOT NULL,
    [ClientId]              INT            NULL,
    [OrganizationId]        INT            NOT NULL,
    [Score]                 INT            NULL,
    [AssignedToId]          INT            NOT NULL,
    [ProviderId]            INT            NULL,
    [Version]               INT            NULL,
    [IsComplete]            BIT            NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_org_ScreeningToolInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_org_ScreeningToolInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_org_ScreeningToolInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_org_ScreeningToolInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [Result]                NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ScreeningToolInfo] PRIMARY KEY CLUSTERED ([ScreeningToolId] ASC),
    CONSTRAINT [FK_ScreeningToolInfo_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId])
);








GO
CREATE NONCLUSTERED INDEX [IX_ScreeningToolInfo_ClientId]
    ON [org].[ScreeningToolInfo]([ClientId] ASC);

