CREATE TABLE [pat].[Consents] (
    [ConsentsId]              INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                INT            NOT NULL,
    [GuardianId]              INT            NULL,
    [GuardianName]            NVARCHAR (50)  NULL,
    [Signature]               NVARCHAR (MAX) NULL,
    [FormTypeId]              INT            NOT NULL,
    [SignOn]                  DATETIME2 (7)  NOT NULL,
    [Status]                  INT            NOT NULL,
    [EmergencyContactId]      INT            NULL,
    [EmergencyContactAddress] NVARCHAR (255) NULL,
    [CreatedBy]               INT            CONSTRAINT [df_pat_Consents_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]               DATETIME2 (7)  CONSTRAINT [df_pat_Consents_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]        NVARCHAR (MAX) NULL,
    [LastModifiedBy]          INT            NULL,
    [LastModifiedOn]          DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]   NVARCHAR (MAX) NULL,
    [IsActive]                BIT            CONSTRAINT [df_pat_Consents_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]               BIT            CONSTRAINT [df_pat_Consents_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]               INT            NULL,
    [DeletedOn]               DATETIME2 (7)  NULL,
    [DeletedIpAddress]        NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_Consents] PRIMARY KEY CLUSTERED ([ConsentsId] ASC),
    CONSTRAINT [FK_Consents_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_Consents_ClientId]
    ON [pat].[Consents]([ClientId] ASC);

