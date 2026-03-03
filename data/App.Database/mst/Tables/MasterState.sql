CREATE TABLE [mst].[MasterState] (
    [StateId]               INT            IDENTITY (1, 1) NOT NULL,
    [StateName]             VARCHAR (50)   NULL,
    [CountryID]             INT            NULL,
    [CreatedBy]             INT            CONSTRAINT [df_mst_MasterState_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_mst_MasterState_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_mst_MasterState_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_mst_MasterState_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [OrganizationId]        INT            NULL,
    [StateShortName]        VARCHAR (10)   NULL,
    CONSTRAINT [PK_MasterState] PRIMARY KEY CLUSTERED ([StateId] ASC),
    CONSTRAINT [FK_MasterState_MasterCountries_CountryID] FOREIGN KEY ([CountryID]) REFERENCES [mst].[MasterCountries] ([CountryID])
);






GO
CREATE NONCLUSTERED INDEX [IX_MasterState_CountryID]
    ON [mst].[MasterState]([CountryID] ASC);

