CREATE TABLE [pat].[EducationalWorkHistory] (
    [EducationalWorkHistoryId] INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                 INT            NOT NULL,
    [HighestEducation]         NVARCHAR (MAX) NOT NULL,
    [CurrentEmployment]        NVARCHAR (MAX) NOT NULL,
    [PreviousEmployment]       NVARCHAR (MAX) NOT NULL,
    [MilitaryExperience]       NVARCHAR (MAX) NOT NULL,
    [CreatedBy]                INT            CONSTRAINT [df_pat_EducationalWorkHistory_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                DATETIME2 (7)  CONSTRAINT [df_pat_EducationalWorkHistory_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]         NVARCHAR (MAX) NULL,
    [LastModifiedBy]           INT            NULL,
    [LastModifiedOn]           DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]    NVARCHAR (MAX) NULL,
    [IsActive]                 BIT            CONSTRAINT [df_pat_EducationalWorkHistory_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                BIT            CONSTRAINT [df_pat_EducationalWorkHistory_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                INT            NULL,
    [DeletedOn]                DATETIME2 (7)  NULL,
    [DeletedIpAddress]         NVARCHAR (MAX) NULL,
    [AcademicPerformance]      NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [SchoolSocialExperience]   NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [ProgressNoteId]           INT            NULL,
    CONSTRAINT [PK_EducationalWorkHistory] PRIMARY KEY CLUSTERED ([EducationalWorkHistoryId] ASC),
    CONSTRAINT [FK_EducationalWorkHistory_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_EducationalWorkHistory_ClientId]
    ON [pat].[EducationalWorkHistory]([ClientId] ASC);

