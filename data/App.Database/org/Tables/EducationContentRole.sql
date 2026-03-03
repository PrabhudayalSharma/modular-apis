CREATE TABLE [org].[EducationContentRole] (
    [EContentRoleId] INT IDENTITY (1, 1) NOT NULL,
    [EContentId]     INT NULL,
    [AgencyRoleId]   INT NULL,
    CONSTRAINT [PK_EducationContentRole] PRIMARY KEY CLUSTERED ([EContentRoleId] ASC),
    CONSTRAINT [FK_EducationContentsRole_EContentId] FOREIGN KEY ([EContentId]) REFERENCES [org].[EducationContents] ([EContentId])
);

