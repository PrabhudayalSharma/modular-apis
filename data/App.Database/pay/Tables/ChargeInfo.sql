CREATE TABLE [pay].[ChargeInfo] (
    [ChargeInfoId]          INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]              INT            NULL,
    [Amount]                NVARCHAR (MAX) NULL,
    [ProviderId]            INT            NULL,
    [AppoinmentId]          INT            NULL,
    [ChargeId]              NVARCHAR (MAX) NULL,
    [IsRefunded]            BIT            NOT NULL,
    [RefundAmount]          NVARCHAR (MAX) NULL,
    [RefundReason]          NVARCHAR (MAX) NULL,
    [CreatedBy]             INT            CONSTRAINT [df_pay_ChargeInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_pay_ChargeInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_pay_ChargeInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_pay_ChargeInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [RefundDate]            DATETIME2 (7)  NULL,
    [RefundType]            INT            NULL,
    CONSTRAINT [PK_ChargeInfo] PRIMARY KEY CLUSTERED ([ChargeInfoId] ASC),
    CONSTRAINT [FK_ChargeInfo_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId])
);








GO
CREATE NONCLUSTERED INDEX [IX_ChargeInfo_ClientId]
    ON [pay].[ChargeInfo]([ClientId] ASC);

