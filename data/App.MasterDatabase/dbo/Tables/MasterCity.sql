CREATE TABLE [dbo].[MasterCity] (
    [CityId]                INT            IDENTITY (1, 1) NOT NULL,
    [CityName]              VARCHAR (50)   NULL,
    [StateID]               INT            NULL,
    [MasterStateStateId]    INT            NULL,
    [CreatedBy]             INT            CONSTRAINT [df_dbo_MasterCity_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_dbo_MasterCity_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_dbo_MasterCity_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_dbo_MasterCity_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [OrganizationId]        INT            NULL,
    CONSTRAINT [PK_MasterCity] PRIMARY KEY CLUSTERED ([CityId] ASC),
    CONSTRAINT [FK_MasterCity_MasterState_MasterStateStateId] FOREIGN KEY ([MasterStateStateId]) REFERENCES [dbo].[MasterState] ([StateId])
);



