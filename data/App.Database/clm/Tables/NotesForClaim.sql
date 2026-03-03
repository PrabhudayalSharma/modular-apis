CREATE TABLE [clm].[NotesForClaim] (
    [NotesForClaimId]       INT            IDENTITY (1, 1) NOT NULL,
    [ClaimServiceLineId]    INT            NULL,
    [notes]                 VARCHAR (MAX)  NULL,
    [CreatedBy]             INT            CONSTRAINT [df_clm_NotesForClaim_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_clm_NotesForClaim_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_clm_NotesForClaim_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_clm_NotesForClaim_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [ClaimId]               INT            NULL,
    CONSTRAINT [PK_NotesForClaim] PRIMARY KEY CLUSTERED ([NotesForClaimId] ASC),
    CONSTRAINT [FK_NotesForClaim_Claims_ClaimId] FOREIGN KEY ([ClaimId]) REFERENCES [clm].[Claims] ([ClaimId])
);






GO
CREATE NONCLUSTERED INDEX [IX_NotesForClaim_ClaimId]
    ON [clm].[NotesForClaim]([ClaimId] ASC);

