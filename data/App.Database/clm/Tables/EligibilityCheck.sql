CREATE TABLE [clm].[EligibilityCheck] (
    [EligibilityCheckId]    INT            IDENTITY (1, 1) NOT NULL,
    [StartDate]             DATETIME       NOT NULL,
    [EndDate]               DATETIME       NOT NULL,
    [Id]                    INT            NOT NULL,
    [ins_addr_1]            NVARCHAR (MAX) NULL,
    [ins_state]             NVARCHAR (MAX) NULL,
    [ins_name_l]            NVARCHAR (MAX) NULL,
    [plan_number]           NVARCHAR (MAX) NULL,
    [group_number]          NVARCHAR (MAX) NULL,
    [plan_begin_date]       NVARCHAR (MAX) NULL,
    [ins_zip]               NVARCHAR (MAX) NULL,
    [ins_dob]               NVARCHAR (MAX) NULL,
    [ins_number]            NVARCHAR (MAX) NULL,
    [elig_result_time]      NVARCHAR (MAX) NULL,
    [ins_name_f]            NVARCHAR (MAX) NULL,
    [ins_sex]               NVARCHAR (MAX) NULL,
    [ins_city]              NVARCHAR (MAX) NULL,
    [eligid]                NVARCHAR (MAX) NULL,
    [elig_result_date]      NVARCHAR (MAX) NULL,
    [CreatedBy]             INT            CONSTRAINT [df_clm_EligibilityCheck_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_clm_EligibilityCheck_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_clm_EligibilityCheck_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_clm_EligibilityCheck_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_EligibilityCheck] PRIMARY KEY CLUSTERED ([EligibilityCheckId] ASC)
);





