CREATE TABLE [prog].[MasterIllnessAndSymptoms] (
    [IllnessAndSymptomsId]  INT            IDENTITY (1, 1) NOT NULL,
    [IllnessType]           VARCHAR (MAX)  NOT NULL,
    [Symptoms]              VARCHAR (MAX)  NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_prog_MasterIllnessAndSymptoms_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_prog_MasterIllnessAndSymptoms_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_prog_MasterIllnessAndSymptoms_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_prog_MasterIllnessAndSymptoms_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [OrganizationId]        INT            NULL,
    CONSTRAINT [PK_MasterIllnessAndSymptoms] PRIMARY KEY CLUSTERED ([IllnessAndSymptomsId] ASC)
);



