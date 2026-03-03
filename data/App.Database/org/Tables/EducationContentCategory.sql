CREATE TABLE [org].[EducationContentCategory] (
    [EContentCategoryId] INT IDENTITY (1, 1) NOT NULL,
    [EContentId]         INT NULL,
    [CategoryId]         INT NULL,
    CONSTRAINT [PK_EducationContentCategory] PRIMARY KEY CLUSTERED ([EContentCategoryId] ASC),
    CONSTRAINT [FK_EducationContentsCategory_EContentId] FOREIGN KEY ([EContentId]) REFERENCES [org].[EducationContents] ([EContentId])
);

