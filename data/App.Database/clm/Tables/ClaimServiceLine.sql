CREATE TABLE [clm].[ClaimServiceLine] (
    [ClaimServiceLineId]    INT             IDENTITY (1, 1) NOT NULL,
    [ClaimId]               INT             NOT NULL,
    [ServiceCode]           VARCHAR (200)   NOT NULL,
    [Modifier1]             VARCHAR (5)     NULL,
    [RateModifier1]         DECIMAL (18, 2) NULL,
    [Modifier2]             VARCHAR (5)     NULL,
    [RateModifier2]         DECIMAL (18, 2) NULL,
    [Modifier3]             VARCHAR (5)     NULL,
    [RateModifier3]         DECIMAL (18, 2) NULL,
    [Modifier4]             VARCHAR (5)     NULL,
    [RateModifier4]         DECIMAL (18, 2) NULL,
    [Rate]                  DECIMAL (18, 2) NOT NULL,
    [Quantity]              INT             NOT NULL,
    [TotalAmount]           DECIMAL (18, 2) NOT NULL,
    [DiagnosisCodePointer1] NVARCHAR (MAX)  NULL,
    [DiagnosisCodePointer2] NVARCHAR (MAX)  NULL,
    [DiagnosisCodePointer3] NVARCHAR (MAX)  NULL,
    [DiagnosisCodePointer4] NVARCHAR (MAX)  NULL,
    [AuthorizationNumber]   NVARCHAR (MAX)  NULL,
    [IsBillable]            BIT             NULL,
    [IsPatientResponsible]  BIT             NULL,
    [ClinicianId]           INT             NULL,
    [RenderingProviderId]   INT             NULL,
    [CustomAddress]         VARCHAR (1000)  NULL,
    [CustomAddressID]       INT             NULL,
    [OfficeAddressID]       INT             NULL,
    [CreatedBy]             INT             CONSTRAINT [df_clm_ClaimServiceLine_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)   CONSTRAINT [df_clm_ClaimServiceLine_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX)  NULL,
    [LastModifiedBy]        INT             NULL,
    [LastModifiedOn]        DATETIME2 (7)   NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX)  NULL,
    [IsActive]              BIT             CONSTRAINT [df_clm_ClaimServiceLine_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT             CONSTRAINT [df_clm_ClaimServiceLine_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT             NULL,
    [DeletedOn]             DATETIME2 (7)   NULL,
    [DeletedIpAddress]      NVARCHAR (MAX)  NULL,
    [AppointmentTypeId]     INT             NULL,
    [IsPrimary]             BIT             NULL,
    [PlaceOfService]        NVARCHAR (MAX)  NULL,
    CONSTRAINT [PK_ClaimServiceLine] PRIMARY KEY CLUSTERED ([ClaimServiceLineId] ASC),
    CONSTRAINT [FK_ClaimServiceLine_Claims_ClaimId] FOREIGN KEY ([ClaimId]) REFERENCES [clm].[Claims] ([ClaimId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ClaimServiceLine_OrgMemberInfo_ClinicianId] FOREIGN KEY ([ClinicianId]) REFERENCES [org].[OrgMemberInfo] ([OrgMemberId]),
    CONSTRAINT [FK_ClaimServiceLine_OrgMemberInfo_RenderingProviderId] FOREIGN KEY ([RenderingProviderId]) REFERENCES [org].[OrgMemberInfo] ([OrgMemberId])
);








GO
CREATE NONCLUSTERED INDEX [IX_ClaimServiceLine_RenderingProviderId]
    ON [clm].[ClaimServiceLine]([RenderingProviderId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_ClaimServiceLine_ClinicianId]
    ON [clm].[ClaimServiceLine]([ClinicianId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_ClaimServiceLine_ClaimId]
    ON [clm].[ClaimServiceLine]([ClaimId] ASC);

