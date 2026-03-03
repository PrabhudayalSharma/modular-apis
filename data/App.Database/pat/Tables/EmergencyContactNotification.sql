CREATE TABLE [pat].[EmergencyContactNotification] (
    [EmargencyContactNotificationId] INT            IDENTITY (1, 1) NOT NULL,
    [ClientEmergencyContactsId]      INT            NOT NULL,
    [EmailNotification]              BIT            NOT NULL,
    [TextNotification]               BIT            NOT NULL,
    [VoiceCallNotification]          BIT            NOT NULL,
    [CreatedBy]                      INT            CONSTRAINT [df_pat_EmargencyContactNotification_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                      DATETIME2 (7)  CONSTRAINT [df_pat_EmargencyContactNotification_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]               NVARCHAR (MAX) NULL,
    [LastModifiedBy]                 INT            NULL,
    [LastModifiedOn]                 DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]          NVARCHAR (MAX) NULL,
    [IsActive]                       BIT            CONSTRAINT [df_pat_EmargencyContactNotification_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                      BIT            CONSTRAINT [df_pat_EmargencyContactNotification_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                      INT            NULL,
    [DeletedOn]                      DATETIME2 (7)  NULL,
    [DeletedIpAddress]               NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_EmargencyContactNotification] PRIMARY KEY CLUSTERED ([EmargencyContactNotificationId] ASC)
);

