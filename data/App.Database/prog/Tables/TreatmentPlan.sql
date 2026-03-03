CREATE TABLE [prog].[TreatmentPlan] (
    [TreatmentPlanId]       INT            IDENTITY (1, 1) NOT NULL,
    [OrganizationId]        INT            NULL,
    [ClientId]              INT            NOT NULL,
    [StaffId]               INT            NULL,
    [AppointmentId]         INT            NOT NULL,
    [DateInitated]          DATETIME2 (7)  NULL,
    [StartTime]             DATETIME2 (7)  NULL,
    [NextReview]            DATETIME2 (7)  NULL,
    [DateClosed]            DATETIME2 (7)  NULL,
    [ReasonClosed]          INT            NULL,
    [Comments]              VARCHAR (MAX)  NOT NULL,
    [Signature]             VARCHAR (500)  NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_TreatmentPlan_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_TreatmentPlan_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_TreatmentPlan_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_TreatmentPlan_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [ProgressNotesId]       INT            DEFAULT ((0)) NOT NULL,
    [Months]                INT            NULL,
    [CoSignature]           NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_TreatmentPlan] PRIMARY KEY CLUSTERED ([TreatmentPlanId] ASC),
    CONSTRAINT [FK_TreatmentPlan_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_TreatmentPlan_ClientId]
    ON [prog].[TreatmentPlan]([ClientId] ASC);

