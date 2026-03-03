CREATE TABLE [clm].[BatchClaims] (
    [BatchClaimId]          INT            IDENTITY (1, 1) NOT NULL,
    [SentDate]              DATETIME2 (7)  NOT NULL,
    [NoOfClaims]            INT            NOT NULL,
    [FileName]              NVARCHAR (255) NOT NULL,
    [ClearingHouseId]       INT            NULL,
    [OrganizationId]        INT            NULL,
    [CreatedBy]             INT            CONSTRAINT [df_clm_BatchClaims_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_clm_BatchClaims_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_clm_BatchClaims_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_clm_BatchClaims_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_BatchClaims] PRIMARY KEY CLUSTERED ([BatchClaimId] ASC),
    CONSTRAINT [FK_BatchClaims_ClearingHouse_ClearingHouseId] FOREIGN KEY ([ClearingHouseId]) REFERENCES [clm].[ClearingHouse] ([ClearingHouseId])
);






GO
CREATE NONCLUSTERED INDEX [IX_BatchClaims_ClearingHouseId]
    ON [clm].[BatchClaims]([ClearingHouseId] ASC);

