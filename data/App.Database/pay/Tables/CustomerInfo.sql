CREATE TABLE [pay].[CustomerInfo] (
    [CardInfoId]            INT            IDENTITY (1, 1) NOT NULL,
    [CustomerId]            NVARCHAR (MAX) NOT NULL,
    [ClientId]              INT            NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_pay_CustomerInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_pay_CustomerInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_pay_CustomerInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_pay_CustomerInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_CustomerInfo] PRIMARY KEY CLUSTERED ([CardInfoId] ASC),
    CONSTRAINT [FK_CustomerInfo_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_CustomerInfo_ClientId]
    ON [pay].[CustomerInfo]([ClientId] ASC);

