CREATE TABLE [clm].[ClaimServiceLinePaymentDetails] (
    [ClaimServiceLinePaymentDetailsId] INT             IDENTITY (1, 1) NOT NULL,
    [ServiceLineId]                    INT             NULL,
    [Amount]                           DECIMAL (18, 2) NULL,
    [DescriptionType]                  NVARCHAR (100)  NULL,
    [PaymentTypeId]                    INT             NULL,
    [AdjustmentGroupCode]              NVARCHAR (50)   NULL,
    [AdjustmentReasonCode]             NVARCHAR (50)   NULL,
    [PatientInsuranceId]               INT             NULL,
    [PatientId]                        INT             NULL,
    [PaymentDate]                      DATETIME2 (7)   NULL,
    [Notes]                            NVARCHAR (500)  NULL,
    [CreditDebitFlagCode]              NVARCHAR (10)   NULL,
    [PaymentMethodCode]                NVARCHAR (10)   NULL,
    [EDIReferenceNumber]               NVARCHAR (50)   NULL,
    [ResponseProductionDate]           DATETIME2 (7)   NULL,
    [SenderDFIType]                    NVARCHAR (10)   NULL,
    [SenderDFINumber]                  NVARCHAR (50)   NULL,
    [SenderAccountNumberQualifier]     NVARCHAR (10)   NULL,
    [SenderAccountNumber]              NVARCHAR (50)   NULL,
    [ReceiverDFIType]                  NVARCHAR (10)   NULL,
    [ReceiverDFINumber]                NVARCHAR (50)   NULL,
    [ReceiverAccountNumberQualifier]   NVARCHAR (10)   NULL,
    [ReceiverAccountNumber]            NVARCHAR (50)   NULL,
    [ClaimStatusCode]                  NVARCHAR (10)   NULL,
    [ERAClaimId]                       INT             NOT NULL,
    [PaymentCheckDetail]               NVARCHAR (500)  NULL,
    [CreatedBy]                        INT             CONSTRAINT [df_clm_ClaimServiceLinePaymentDetails_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                        DATETIME2 (7)   CONSTRAINT [df_clm_ClaimServiceLinePaymentDetails_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]                 NVARCHAR (MAX)  NULL,
    [LastModifiedBy]                   INT             NULL,
    [LastModifiedOn]                   DATETIME2 (7)   NULL,
    [LastModifiedIpAddress]            NVARCHAR (MAX)  NULL,
    [IsActive]                         BIT             CONSTRAINT [df_clm_ClaimServiceLinePaymentDetails_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                        BIT             CONSTRAINT [df_clm_ClaimServiceLinePaymentDetails_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                        INT             NULL,
    [DeletedOn]                        DATETIME2 (7)   NULL,
    [DeletedIpAddress]                 NVARCHAR (MAX)  NULL,
    [ERAAdjustmentId]                  INT             NULL,
    [InsuranceTypeId]                  INT             NULL,
    CONSTRAINT [PK_ClaimServiceLinePaymentDetails] PRIMARY KEY CLUSTERED ([ClaimServiceLinePaymentDetailsId] ASC),
    CONSTRAINT [FK_ClaimServiceLinePaymentDetails_ClaimServiceLine_ServiceLineId] FOREIGN KEY ([ServiceLineId]) REFERENCES [clm].[ClaimServiceLine] ([ClaimServiceLineId]),
    CONSTRAINT [FK_ClaimServiceLinePaymentDetails_ClientInfo_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [pat].[ClientInfo] ([ClientId]),
    CONSTRAINT [FK_ClaimServiceLinePaymentDetails_ClientInsuranceAndSubscriberInfo_PatientInsuranceId] FOREIGN KEY ([PatientInsuranceId]) REFERENCES [pat].[ClientInsuranceAndSubscriberInfo] ([ClientInsuranceAndSubscriberInfoId]),
    CONSTRAINT [FK_ClaimServiceLinePaymentDetails_MasterPaymentTypes_PaymentTypeId] FOREIGN KEY ([PaymentTypeId]) REFERENCES [mst].[MasterPaymentTypes] ([MasterPaymentTypeId])
);








GO
CREATE NONCLUSTERED INDEX [IX_ClaimServiceLinePaymentDetails_ServiceLineId]
    ON [clm].[ClaimServiceLinePaymentDetails]([ServiceLineId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_ClaimServiceLinePaymentDetails_PaymentTypeId]
    ON [clm].[ClaimServiceLinePaymentDetails]([PaymentTypeId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_ClaimServiceLinePaymentDetails_PatientInsuranceId]
    ON [clm].[ClaimServiceLinePaymentDetails]([PatientInsuranceId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_ClaimServiceLinePaymentDetails_PatientId]
    ON [clm].[ClaimServiceLinePaymentDetails]([PatientId] ASC);

