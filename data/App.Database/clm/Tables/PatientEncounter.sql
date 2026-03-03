CREATE TABLE [clm].[PatientEncounter] (
    [PatientEncounterId]      INT            IDENTITY (1, 1) NOT NULL,
    [PatientID]               INT            NOT NULL,
    [PatientAppointmentId]    INT            NOT NULL,
    [DateOfService]           DATETIME2 (7)  NOT NULL,
    [StartDateTime]           DATETIME2 (7)  NOT NULL,
    [EndDateTime]             DATETIME2 (7)  NOT NULL,
    [StaffID]                 INT            NOT NULL,
    [NonBillableNotes]        NVARCHAR (MAX) NOT NULL,
    [IsBillableEncounter]     BIT            NULL,
    [OfficeAddressID]         INT            NULL,
    [ServiceLocationID]       INT            NULL,
    [Status]                  NVARCHAR (MAX) NOT NULL,
    [NotetypeId]              INT            NULL,
    [OrganizationID]          INT            NOT NULL,
    [CustomAddress]           NVARCHAR (MAX) NOT NULL,
    [CustomAddressID]         INT            NULL,
    [AppointmentTypeId]       INT            NOT NULL,
    [MasterPatientLocationId] INT            NOT NULL,
    [CreatedBy]               INT            CONSTRAINT [df_clm_PatientEncounter_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]               DATETIME2 (7)  CONSTRAINT [df_clm_PatientEncounter_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]        NVARCHAR (MAX) NULL,
    [LastModifiedBy]          INT            NULL,
    [LastModifiedOn]          DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]   NVARCHAR (MAX) NULL,
    [IsActive]                BIT            CONSTRAINT [df_clm_PatientEncounter_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]               BIT            CONSTRAINT [df_clm_PatientEncounter_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]               INT            NULL,
    [DeletedOn]               DATETIME2 (7)  NULL,
    [DeletedIpAddress]        NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_PatientEncounter] PRIMARY KEY CLUSTERED ([PatientEncounterId] ASC),
    CONSTRAINT [FK_PatientEncounter_ClientAppointments_PatientAppointmentId] FOREIGN KEY ([PatientAppointmentId]) REFERENCES [pat].[ClientAppointments] ([AppointmentId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PatientEncounter_ClientContactInfo_OfficeAddressID] FOREIGN KEY ([OfficeAddressID]) REFERENCES [pat].[ClientContactInfo] ([ClientContactInfoId]),
    CONSTRAINT [FK_PatientEncounter_ClientInfo_PatientID] FOREIGN KEY ([PatientID]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PatientEncounter_MasterAppointmentType_AppointmentTypeId] FOREIGN KEY ([AppointmentTypeId]) REFERENCES [mst].[MasterAppointmentType] ([AppointmentTypeId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PatientEncounter_OrgMemberInfo_StaffID] FOREIGN KEY ([StaffID]) REFERENCES [org].[OrgMemberInfo] ([OrgMemberId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_PatientEncounter_StaffID]
    ON [clm].[PatientEncounter]([StaffID] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_PatientEncounter_PatientID]
    ON [clm].[PatientEncounter]([PatientID] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_PatientEncounter_PatientAppointmentId]
    ON [clm].[PatientEncounter]([PatientAppointmentId] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_PatientEncounter_OfficeAddressID]
    ON [clm].[PatientEncounter]([OfficeAddressID] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_PatientEncounter_AppointmentTypeId]
    ON [clm].[PatientEncounter]([AppointmentTypeId] ASC);

