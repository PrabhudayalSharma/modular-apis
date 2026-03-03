CREATE TABLE [pat].[ClientCreditCardInfo] (
    [ClientCreditCardInfoId]       INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                     INT            NULL,
    [TypeOfCardId]                 INT            NULL,
    [Name]                         NVARCHAR (MAX) NOT NULL,
    [CardNumber]                   NVARCHAR (MAX) NOT NULL,
    [ExpDate]                      DATETIME2 (7)  NULL,
    [CVV]                          NVARCHAR (MAX) NOT NULL,
    [ConsentToChargeBalanceOnFile] BIT            NULL,
    [CreatedBy]                    INT            CONSTRAINT [df_dbo_ClientCreditCardInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedIpAddress]             NVARCHAR (MAX) NULL,
    [CreatedOn]                    DATETIME2 (7)  CONSTRAINT [df_dbo_ClientCreditCardInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [DeletedBy]                    INT            NULL,
    [DeletedIpAddress]             NVARCHAR (MAX) NULL,
    [DeletedOn]                    DATETIME2 (7)  NULL,
    [IsActive]                     BIT            CONSTRAINT [df_dbo_ClientCreditCardInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                    BIT            CONSTRAINT [df_dbo_ClientCreditCardInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]               INT            NULL,
    [LastModifiedIpAddress]        NVARCHAR (MAX) NULL,
    [LastModifiedOn]               DATETIME2 (7)  NULL,
    CONSTRAINT [PK_ClientCreditCardInfo] PRIMARY KEY CLUSTERED ([ClientCreditCardInfoId] ASC)
);

