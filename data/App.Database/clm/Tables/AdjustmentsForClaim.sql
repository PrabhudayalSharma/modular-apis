CREATE TABLE [clm].[AdjustmentsForClaim] (
    [AdjustmentsForClaimId] INT             IDENTITY (1, 1) NOT NULL,
    [AdjustmentDate]        DATETIME2 (7)   NOT NULL,
    [AddjustmentReasonId]   INT             NOT NULL,
    [AdjustmentTypeId]      INT             NOT NULL,
    [Amount]                DECIMAL (18, 2) NOT NULL,
    [Note]                  NVARCHAR (MAX)  NULL,
    [ClaimServiceLineId]    INT             NULL,
    [CreatedBy]             INT             CONSTRAINT [df_clm_AdjustmentsForClaim_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)   CONSTRAINT [df_clm_AdjustmentsForClaim_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX)  NULL,
    [LastModifiedBy]        INT             NULL,
    [LastModifiedOn]        DATETIME2 (7)   NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX)  NULL,
    [IsActive]              BIT             CONSTRAINT [df_clm_AdjustmentsForClaim_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT             CONSTRAINT [df_clm_AdjustmentsForClaim_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT             NULL,
    [DeletedOn]             DATETIME2 (7)   NULL,
    [DeletedIpAddress]      NVARCHAR (MAX)  NULL,
    CONSTRAINT [PK_AdjustmentsForClaim] PRIMARY KEY CLUSTERED ([AdjustmentsForClaimId] ASC)
);



