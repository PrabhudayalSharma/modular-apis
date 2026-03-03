CREATE TABLE [clm].[ClaimUploadResponse] (
    [ClaimUploadResponseId] INT            IDENTITY (1, 1) NOT NULL,
    [PatientId]             INT            NOT NULL,
    [EncounterId]           INT            NULL,
    [ClaimId]               NVARCHAR (MAX) NOT NULL,
    [ClaimMDId]             NVARCHAR (MAX) NOT NULL,
    [BatchId]               NVARCHAR (MAX) NOT NULL,
    [BillNpi]               NVARCHAR (MAX) NOT NULL,
    [BillTaxId]             NVARCHAR (MAX) NOT NULL,
    [Fdos]                  NVARCHAR (MAX) NOT NULL,
    [Fileid]                NVARCHAR (MAX) NOT NULL,
    [Filename]              NVARCHAR (MAX) NOT NULL,
    [InsNumber]             NVARCHAR (MAX) NOT NULL,
    [PayerId]               NVARCHAR (MAX) NOT NULL,
    [Pcn]                   NVARCHAR (MAX) NOT NULL,
    [SenderIcn]             NVARCHAR (MAX) NOT NULL,
    [SenderName]            NVARCHAR (MAX) NOT NULL,
    [SenderId]              NVARCHAR (MAX) NULL,
    [Status]                NVARCHAR (MAX) NOT NULL,
    [TotalCharge]           FLOAT (53)     NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_clm_ClaimUploadResponse_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_clm_ClaimUploadResponse_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_clm_ClaimUploadResponse_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_clm_ClaimUploadResponse_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_ClaimUploadResponse] PRIMARY KEY CLUSTERED ([ClaimUploadResponseId] ASC),
    CONSTRAINT [FK_ClaimUploadResponse_ClientAppointments_EncounterId] FOREIGN KEY ([EncounterId]) REFERENCES [pat].[ClientAppointments] ([AppointmentId]),
    CONSTRAINT [FK_ClaimUploadResponse_ClientInfo_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [pat].[ClientInfo] ([ClientId])
);








GO
CREATE NONCLUSTERED INDEX [IX_ClaimUploadResponse_PatientId]
    ON [clm].[ClaimUploadResponse]([PatientId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_ClaimUploadResponse_EncounterId]
    ON [clm].[ClaimUploadResponse]([EncounterId] ASC);

