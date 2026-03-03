CREATE TABLE [mst].[MasterAdjustmentGroupCode] (
    [MasterAdjustmentGroupCodeId] INT            IDENTITY (1, 1) NOT NULL,
    [GroupCode]                   VARCHAR (50)   NOT NULL,
    [ReasonCode]                  VARCHAR (50)   NULL,
    [CodeDescription]             NVARCHAR (MAX) NOT NULL,
    [CreatedBy]                   INT            CONSTRAINT [df_mst_MasterAdjustmentGroupCode_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                   DATETIME2 (7)  CONSTRAINT [df_mst_MasterAdjustmentGroupCode_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]            NVARCHAR (MAX) NULL,
    [LastModifiedBy]              INT            NULL,
    [LastModifiedOn]              DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]       NVARCHAR (MAX) NULL,
    [IsActive]                    BIT            CONSTRAINT [df_mst_MasterAdjustmentGroupCode_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                   BIT            CONSTRAINT [df_mst_MasterAdjustmentGroupCode_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                   INT            NULL,
    [DeletedOn]                   DATETIME2 (7)  NULL,
    [DeletedIpAddress]            NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_MasterAdjustmentGroupCode] PRIMARY KEY CLUSTERED ([MasterAdjustmentGroupCodeId] ASC)
);



