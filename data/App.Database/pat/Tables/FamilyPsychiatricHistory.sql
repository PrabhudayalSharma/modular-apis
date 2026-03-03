CREATE TABLE [pat].[FamilyPsychiatricHistory] (
    [FamilyPsychiatricHistoryId]   INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                     INT            NOT NULL,
    [CheckMentalHealthConcerns]    BIT            NOT NULL,
    [DepressionFamilyMember]       NVARCHAR (MAX) NULL,
    [DepressionComments]           NVARCHAR (MAX) NULL,
    [BipolarFamilyMember]          NVARCHAR (MAX) NULL,
    [BipolarComments]              NVARCHAR (MAX) NULL,
    [PosttraumaticFamilyMember]    NVARCHAR (MAX) NULL,
    [PosttraumaticComments]        NVARCHAR (MAX) NULL,
    [PanicAttacksFamilyMember]     NVARCHAR (MAX) NULL,
    [PanicAttacksComments]         NVARCHAR (MAX) NULL,
    [SchizophreniaFamilyMember]    NVARCHAR (MAX) NULL,
    [SchizophreniaComments]        NVARCHAR (MAX) NULL,
    [SubstanceAbuseFamilyMember]   NVARCHAR (MAX) NULL,
    [SubstanceAbuseComments]       NVARCHAR (MAX) NULL,
    [EatingDisorderFamilyMember]   NVARCHAR (MAX) NULL,
    [EatingDisorderComments]       NVARCHAR (MAX) NULL,
    [AutismFamilyMember]           NVARCHAR (MAX) NULL,
    [AutismComments]               NVARCHAR (MAX) NULL,
    [SuicideFamilyMember]          NVARCHAR (MAX) NULL,
    [SuicideComments]              NVARCHAR (MAX) NULL,
    [OtherFamilyMember]            NVARCHAR (MAX) NULL,
    [OtherComments]                NVARCHAR (MAX) NULL,
    [CreatedBy]                    INT            CONSTRAINT [df_pat_FamilyPsychiatricHistory_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                    DATETIME2 (7)  CONSTRAINT [df_pat_FamilyPsychiatricHistory_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]             NVARCHAR (MAX) NULL,
    [LastModifiedBy]               INT            NULL,
    [LastModifiedOn]               DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]        NVARCHAR (MAX) NULL,
    [IsActive]                     BIT            CONSTRAINT [df_pat_FamilyPsychiatricHistory_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                    BIT            CONSTRAINT [df_pat_FamilyPsychiatricHistory_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                    INT            NULL,
    [DeletedOn]                    DATETIME2 (7)  NULL,
    [DeletedIpAddress]             NVARCHAR (MAX) NULL,
    [NarrativeSummary]             NVARCHAR (MAX) NULL,
    [ExtendedBiologicalRelatives]  NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [ImmediateBiologicalRelatives] NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [ProgressNoteId]               INT            NULL,
    CONSTRAINT [PK_FamilyPsychiatricHistory] PRIMARY KEY CLUSTERED ([FamilyPsychiatricHistoryId] ASC),
    CONSTRAINT [FK_FamilyPsychiatricHistory_ClientInfo_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [pat].[ClientInfo] ([ClientId]) ON DELETE CASCADE
);








GO
CREATE NONCLUSTERED INDEX [IX_FamilyPsychiatricHistory_ClientId]
    ON [pat].[FamilyPsychiatricHistory]([ClientId] ASC);

