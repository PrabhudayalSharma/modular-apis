CREATE TABLE [pat].[PracticeAssignment] (
    [PracticeAssignmentId]   INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]               INT            NOT NULL,
    [PrescribingClinicianId] INT            NULL,
    [TherapistId]            INT            NULL,
    [PrimaryLocationId]      INT            NULL,
    [PrimaryDiagnosis]       VARCHAR (100)  NULL,
    [CreatedBy]              INT            CONSTRAINT [df_pat_PracticeAssignment_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]              DATETIME2 (7)  CONSTRAINT [df_pat_PracticeAssignment_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]       NVARCHAR (MAX) NULL,
    [LastModifiedBy]         INT            NULL,
    [LastModifiedOn]         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]  NVARCHAR (MAX) NULL,
    [IsActive]               BIT            CONSTRAINT [df_pat_PracticeAssignment_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]              BIT            CONSTRAINT [df_pat_PracticeAssignment_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]              INT            NULL,
    [DeletedOn]              DATETIME2 (7)  NULL,
    [DeletedIpAddress]       NVARCHAR (MAX) NULL,
    [VersionId]              INT            NULL,
    [Guid]                   NVARCHAR (100) NULL,
    CONSTRAINT [PK_PracticeAssignment] PRIMARY KEY CLUSTERED ([PracticeAssignmentId] ASC),
    CONSTRAINT [FK_PracticeAssignment_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);




GO
CREATE NONCLUSTERED INDEX [IX_PracticeAssignment_ClientId]
    ON [pat].[PracticeAssignment]([ClientId] ASC);

