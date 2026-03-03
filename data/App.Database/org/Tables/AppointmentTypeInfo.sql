CREATE TABLE [org].[AppointmentTypeInfo] (
    [AppointmentTypeInfoId] INT             IDENTITY (1, 1) NOT NULL,
    [AppointmentTypeId]     INT             NULL,
    [AppointmentId]         INT             NULL,
    [Fees]                  DECIMAL (18, 2) NULL,
    [ModifierId]            VARCHAR (50)    NULL,
    [CreatedBy]             INT             CONSTRAINT [df_org_AppointmentTypeInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)   CONSTRAINT [df_org_AppointmentTypeInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX)  NULL,
    [LastModifiedBy]        INT             NULL,
    [LastModifiedOn]        DATETIME2 (7)   NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX)  NULL,
    [IsActive]              BIT             CONSTRAINT [df_org_AppointmentTypeInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT             CONSTRAINT [df_org_AppointmentTypeInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT             NULL,
    [DeletedOn]             DATETIME2 (7)   NULL,
    [DeletedIpAddress]      NVARCHAR (MAX)  NULL,
    CONSTRAINT [PK_AppointmentTypeInfo] PRIMARY KEY CLUSTERED ([AppointmentTypeInfoId] ASC)
);



