CREATE TABLE [pay].[PaymentInfo] (
    [PaymentId]             INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]              INT            NULL,
    [Amount]                NVARCHAR (MAX) NULL,
    [AppoinmentId]          INT            NULL,
    [PayemntType]           INT            NULL,
    [PrimaryCPTAmount]      NVARCHAR (MAX) NULL,
    [CreatedBy]             INT            CONSTRAINT [df_pay_PaymentInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_pay_PaymentInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_pay_PaymentInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_pay_PaymentInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [ClaimServiceLineId]    INT            NULL,
    CONSTRAINT [PK_PaymentInfo] PRIMARY KEY CLUSTERED ([PaymentId] ASC),
    CONSTRAINT [FK_PaymentInfo_ClaimServiceLine_ClaimServiceLineId] FOREIGN KEY ([ClaimServiceLineId]) REFERENCES [clm].[ClaimServiceLine] ([ClaimServiceLineId]),
    CONSTRAINT [FK_PaymentInfo_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId])
);








GO
CREATE NONCLUSTERED INDEX [IX_PaymentInfo_ClientId]
    ON [pay].[PaymentInfo]([ClientId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_PaymentInfo_ClaimServiceLineId]
    ON [pay].[PaymentInfo]([ClaimServiceLineId] ASC);

