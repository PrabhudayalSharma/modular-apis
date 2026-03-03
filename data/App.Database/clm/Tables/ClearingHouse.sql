CREATE TABLE [clm].[ClearingHouse] (
    [ClearingHouseId]       INT            IDENTITY (1, 1) NOT NULL,
    [ClearingHouseName]     NVARCHAR (255) NOT NULL,
    [SenderID]              NVARCHAR (50)  NULL,
    [ReceiverID]            NVARCHAR (50)  NULL,
    [InterchangeQualifier]  NVARCHAR (50)  NULL,
    [FTPURL]                NVARCHAR (255) NULL,
    [FTPUsername]           NVARCHAR (50)  NULL,
    [FTPPassword]           NVARCHAR (50)  NULL,
    [Path837]               NVARCHAR (255) NULL,
    [Path835]               NVARCHAR (255) NULL,
    [Path276]               NVARCHAR (255) NULL,
    [Path277]               NVARCHAR (255) NULL,
    [Path271]               NVARCHAR (255) NULL,
    [OrganizationID]        INT            NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_clm_ClearingHouse_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_clm_ClearingHouse_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_clm_ClearingHouse_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_clm_ClearingHouse_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ClearingHouse] PRIMARY KEY CLUSTERED ([ClearingHouseId] ASC)
);



