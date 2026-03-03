CREATE TABLE [org].[Procedure] (
    [ProcedureAppointmentId] INT            IDENTITY (1, 1) NOT NULL,
    [ProcedureId]            VARCHAR (100)  NULL,
    [CPTCode]                VARCHAR (50)   NULL,
    [Description]            VARCHAR (200)  NULL,
    [ServiceUnit]            VARCHAR (50)   NULL,
    [Fee]                    INT            NULL,
    [PlaceOfServiceId]       INT            NULL,
    [DefaultApptDurationId]  INT            NULL,
    [ColorAssignedId]        INT            NULL,
    [BillInsurance]          BIT            NULL,
    [AddOnCharge]            BIT            NULL,
    [AllowableVisit]         BIT            NULL,
    [PatientReminder]        BIT            NULL,
    [DefaultAsNextAppt]      BIT            NULL,
    [TelehealthService]      BIT            NULL,
    [LaboratoryService]      BIT            NULL,
    [Inactive]               BIT            NULL,
    [CreatedBy]              INT            CONSTRAINT [df_org_Procedure_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]              DATETIME2 (7)  CONSTRAINT [df_org_Procedure_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]       NVARCHAR (MAX) NULL,
    [LastModifiedBy]         INT            NULL,
    [LastModifiedOn]         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]  NVARCHAR (MAX) NULL,
    [IsActive]               BIT            CONSTRAINT [df_org_Procedure_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]              BIT            CONSTRAINT [df_org_Procedure_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]              INT            NULL,
    [DeletedOn]              DATETIME2 (7)  NULL,
    [DeletedIpAddress]       NVARCHAR (MAX) NULL,
    [ProgressNoteTypeId]     INT            NULL,
    [Modifier]               VARCHAR (200)  NULL,
    [OrganizationId]         INT            NULL,
    [NewVisitSpecialist]     BIT            NULL,
    [NewVisitTherapist]      BIT            NULL,
    [IsCancelNote]           BIT            DEFAULT (NULL) NULL,
    CONSTRAINT [PK_Procedure] PRIMARY KEY CLUSTERED ([ProcedureAppointmentId] ASC)
);





