CREATE TABLE [mst].[MasterAdjustmentType] (
    [MasterAdjustmentTypeId] INT            IDENTITY (1, 1) NOT NULL,
    [PaymentType]            INT            NULL,
    [Description]            NVARCHAR (MAX) NULL,
    [CreatedBy]              INT            NOT NULL,
    [CreatedOn]              DATETIME2 (7)  NOT NULL,
    [CreatedIpAddress]       NVARCHAR (MAX) NULL,
    [LastModifiedBy]         INT            NULL,
    [LastModifiedOn]         DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]  NVARCHAR (MAX) NULL,
    [IsActive]               BIT            NOT NULL,
    [IsDeleted]              BIT            NOT NULL,
    [DeletedBy]              INT            NULL,
    [DeletedOn]              DATETIME2 (7)  NULL,
    [DeletedIpAddress]       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_MasterAdjustmentType] PRIMARY KEY CLUSTERED ([MasterAdjustmentTypeId] ASC)
);

