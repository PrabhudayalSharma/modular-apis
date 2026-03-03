CREATE TABLE [clm].[Claims] (
    [ClaimId]               INT            IDENTITY (1, 1) NOT NULL,
    [DOS]                   DATETIME2 (7)  NOT NULL,
    [ServiceLocationID]     INT            NULL,
    [ClaimStatus]           INT            NULL,
    [ProviderId]            INT            NULL,
    [RenderingProviderId]   INT            NULL,
    [PatientInsuranceId]    INT            NULL,
    [PatientId]             INT            NOT NULL,
    [OfficeAddressID]       INT            NULL,
    [OrganizationId]        INT            NULL,
    [CustomAddress]         VARCHAR (1000) NULL,
    [PatientAddressID]      INT            NOT NULL,
    [AdditionalClaimInfo]   VARCHAR (200)  NULL,
    [SubmissionType]        INT            NULL,
    [SubmittedDate]         DATETIME2 (7)  NULL,
    [ClaimPaymentStatus]    INT            NULL,
    [ClaimSettledDate]      DATETIME2 (7)  NULL,
    [ClientInfoId]          INT            NULL,
    [CreatedBy]             INT            CONSTRAINT [df_clm_Claims_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_clm_Claims_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_clm_Claims_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_clm_Claims_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [AppointmentId]         INT            NULL,
    [Filename]              NVARCHAR (MAX) NULL,
    [PatNameForIns]         NVARCHAR (MAX) NULL,
    [IsPatientResponsible]  BIT            NULL,
    CONSTRAINT [PK_Claims] PRIMARY KEY CLUSTERED ([ClaimId] ASC),
    CONSTRAINT [FK_Claims_ClientAddressContactInfo_PatientAddressID] FOREIGN KEY ([PatientAddressID]) REFERENCES [pat].[ClientAddressContactInfo] ([ClientAddressContactInfoId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Claims_ClientInfo_ClientInfoClientId] FOREIGN KEY ([ClientInfoId]) REFERENCES [pat].[ClientInfo] ([ClientId]),
    CONSTRAINT [FK_Claims_ClientInsuranceAndSubscriberInfo_PatientInsuranceId] FOREIGN KEY ([PatientInsuranceId]) REFERENCES [pat].[ClientInsuranceAndSubscriberInfo] ([ClientInsuranceAndSubscriberInfoId]),
    CONSTRAINT [FK_Claims_MasterClaimStatus_ClaimStatus] FOREIGN KEY ([ClaimStatus]) REFERENCES [mst].[MasterClaimStatus] ([MasterClaimStatusId]),
    CONSTRAINT [FK_Claims_OrgMemberInfo_ProviderId] FOREIGN KEY ([ProviderId]) REFERENCES [org].[OrgMemberInfo] ([OrgMemberId]),
    CONSTRAINT [FK_Claims_OrgMemberInfo_RenderingProviderId] FOREIGN KEY ([RenderingProviderId]) REFERENCES [org].[OrgMemberInfo] ([OrgMemberId])
);








GO
CREATE NONCLUSTERED INDEX [IX_Claims_RenderingProviderId]
    ON [clm].[Claims]([RenderingProviderId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Claims_ProviderId]
    ON [clm].[Claims]([ProviderId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Claims_PatientInsuranceId]
    ON [clm].[Claims]([PatientInsuranceId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Claims_PatientAddressID]
    ON [clm].[Claims]([PatientAddressID] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Claims_ClientInfoId]
    ON [clm].[Claims]([ClientInfoId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Claims_ClaimStatus]
    ON [clm].[Claims]([ClaimStatus] ASC);

