CREATE TABLE [org].[OrgPatientGroupEnrollment] (
    [PatientGroupEnrollmentId] INT            IDENTITY (1, 1) NOT NULL,
    [GroupAssignmentId]        INT            NOT NULL,
    [ClientId]                 INT            NULL,
    [StartDate]                DATETIME2 (7)  NULL,
    [EndDate]                  DATETIME2 (7)  NULL,
    [CreatedBy]                INT            NOT NULL,
    [CreatedOn]                DATETIME2 (7)  NOT NULL,
    [CreatedIpAddress]         NVARCHAR (MAX) NULL,
    [LastModifiedBy]           INT            NULL,
    [LastModifiedOn]           DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]    NVARCHAR (MAX) NULL,
    [IsActive]                 BIT            NOT NULL,
    [IsDeleted]                BIT            NOT NULL,
    [DeletedBy]                INT            NULL,
    [DeletedOn]                DATETIME2 (7)  NULL,
    [DeletedIpAddress]         NVARCHAR (MAX) NULL,
    PRIMARY KEY CLUSTERED ([PatientGroupEnrollmentId] ASC)
);

