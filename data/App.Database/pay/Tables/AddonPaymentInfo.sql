CREATE TABLE [pay].[AddonPaymentInfo] (
    [AddonPaymentId]        INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]              INT            NULL,
    [AppoinmentId]          INT            NULL,
    [AppointmentTypeInfoId] INT            NULL,
    [AddonCPTAmount]        NVARCHAR (MAX) NULL,
    [CreatedBy]             INT            CONSTRAINT [df_pay_AddonPaymentInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_pay_AddonPaymentInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_pay_AddonPaymentInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_pay_AddonPaymentInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [ClaimServiceLineId]    INT            NULL,
    CONSTRAINT [PK_AddonPaymentInfo] PRIMARY KEY CLUSTERED ([AddonPaymentId] ASC),
    CONSTRAINT [FK_AddonPaymentInfo_ClaimServiceLine_ClaimServiceLineId] FOREIGN KEY ([ClaimServiceLineId]) REFERENCES [clm].[ClaimServiceLine] ([ClaimServiceLineId]),
    CONSTRAINT [FK_AddonPaymentInfo_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId])
);








GO
CREATE NONCLUSTERED INDEX [IX_AddonPaymentInfo_ClientId]
    ON [pay].[AddonPaymentInfo]([ClientId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_AddonPaymentInfo_ClaimServiceLineId]
    ON [pay].[AddonPaymentInfo]([ClaimServiceLineId] ASC);

