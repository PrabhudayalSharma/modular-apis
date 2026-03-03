CREATE TABLE [pat].[ReferralSource] (
    [ReferralId]            INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]              INT            NOT NULL,
    [ReferralSourceId]      INT            NULL,
    [ReferralFullName]      NVARCHAR (MAX) NULL,
    [Address]               NVARCHAR (MAX) NULL,
    [Organization]          NVARCHAR (MAX) NULL,
    [ReferralPhone]         NVARCHAR (300) NULL,
    [ReferralEmail]         NVARCHAR (300) NULL,
    [CreatedBy]             INT            CONSTRAINT [df_pat_ReferralSource_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_pat_ReferralSource_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_pat_ReferralSource_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_pat_ReferralSource_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [VersionId]             INT            NULL,
    [Guid]                  NVARCHAR (100) NULL,
    CONSTRAINT [PK_ReferralSource] PRIMARY KEY CLUSTERED ([ReferralId] ASC),
    CONSTRAINT [FK_ReferralSource_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);




GO
CREATE NONCLUSTERED INDEX [IX_ReferralSource_ClientId]
    ON [pat].[ReferralSource]([ClientId] ASC);

