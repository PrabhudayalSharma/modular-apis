CREATE TABLE [clm].[ClaimResponseMessage] (
    [ClaimResponseMessageId] INT            IDENTITY (1, 1) NOT NULL,
    [claimmd_id]             NVARCHAR (255) NOT NULL,
    [responseid]             NVARCHAR (255) NOT NULL,
    [fields]                 NVARCHAR (255) NULL,
    [status]                 NVARCHAR (255) NOT NULL,
    [mesgid]                 NVARCHAR (255) NOT NULL,
    [message]                NVARCHAR (255) NOT NULL,
    [response_time]          DATETIME2 (7)  NOT NULL,
    [CreatedBy]              INT            CONSTRAINT [df_clm_ClaimResponseMessage_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]              DATETIME2 (7)  CONSTRAINT [df_clm_ClaimResponseMessage_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]       NVARCHAR (MAX) NULL,
    [LastModifiedBy]         INT            NULL,
    [LastModifiedOn]         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]  NVARCHAR (MAX) NULL,
    [IsActive]               BIT            CONSTRAINT [df_clm_ClaimResponseMessage_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]              BIT            CONSTRAINT [df_clm_ClaimResponseMessage_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]              INT            NULL,
    [DeletedOn]              DATETIME2 (7)  NULL,
    [DeletedIpAddress]       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ClaimResponseMessage] PRIMARY KEY CLUSTERED ([ClaimResponseMessageId] ASC)
);



