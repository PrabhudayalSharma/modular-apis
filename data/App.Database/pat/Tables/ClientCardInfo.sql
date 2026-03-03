CREATE TABLE [pat].[ClientCardInfo] (
    [CardId]                INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]              INT            NOT NULL,
    [CardName]              VARCHAR (50)   NOT NULL,
    [CardNumber]            VARCHAR (50)   NOT NULL,
    [ExpDate]               VARCHAR (50)   NOT NULL,
    [ChargeBal]             BIT            NOT NULL,
    [CardCVV]               VARCHAR (50)   NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_org_ClientCardInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_org_ClientCardInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_org_ClientCardInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_org_ClientCardInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ClientCardInfo] PRIMARY KEY CLUSTERED ([CardId] ASC)
);

