CREATE TABLE [clm].[Benefits] (
    [BenefitsId]                   INT            IDENTITY (1, 1) NOT NULL,
    [Insurance_type_description]   NVARCHAR (255) NULL,
    [Insurance_type_code]          NVARCHAR (50)  NULL,
    [Date_of_last_update]          NVARCHAR (50)  NULL,
    [Benefit_code]                 NVARCHAR (50)  NULL,
    [Benefit_coverage_description] NVARCHAR (255) NULL,
    [Benefit_notes]                NVARCHAR (255) NULL,
    [Insurance_plan]               NVARCHAR (MAX) NULL,
    [Benefit_coverage_code]        NVARCHAR (MAX) NULL,
    [Benefit_description]          NVARCHAR (255) NULL,
    [Benefit_amount]               NVARCHAR (50)  NULL,
    [Benefit_level_code]           NVARCHAR (50)  NULL,
    [Benefit_period_code]          NVARCHAR (50)  NULL,
    [Inplan_network]               NVARCHAR (255) NULL,
    [Benefit_level_description]    NVARCHAR (255) NULL,
    [Benefit_period_description]   NVARCHAR (255) NULL,
    [EligibilityCheckId]           INT            NOT NULL,
    [CreatedBy]                    INT            CONSTRAINT [df_clm_Benefits_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                    DATETIME2 (7)  CONSTRAINT [df_clm_Benefits_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]             NVARCHAR (MAX) NULL,
    [LastModifiedBy]               INT            NULL,
    [LastModifiedOn]               DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]        NVARCHAR (MAX) NULL,
    [IsActive]                     BIT            CONSTRAINT [df_clm_Benefits_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                    BIT            CONSTRAINT [df_clm_Benefits_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                    INT            NULL,
    [DeletedOn]                    DATETIME2 (7)  NULL,
    [DeletedIpAddress]             NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_Benefits] PRIMARY KEY CLUSTERED ([BenefitsId] ASC),
    CONSTRAINT [FK_Benefits_EligibilityCheck_EligibilityCheckId] FOREIGN KEY ([EligibilityCheckId]) REFERENCES [clm].[EligibilityCheck] ([EligibilityCheckId]) ON DELETE CASCADE
);






GO
CREATE NONCLUSTERED INDEX [IX_Benefits_EligibilityCheckId]
    ON [clm].[Benefits]([EligibilityCheckId] ASC);

