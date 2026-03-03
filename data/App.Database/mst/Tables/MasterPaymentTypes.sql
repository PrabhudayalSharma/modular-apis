CREATE TABLE [mst].[MasterPaymentTypes] (
    [MasterPaymentTypeId]   INT            IDENTITY (1, 1) NOT NULL,
    [PaymentType]           NVARCHAR (100) NOT NULL,
    [Description]           NVARCHAR (255) NOT NULL,
    [Key]                   NVARCHAR (50)  NOT NULL,
    [OrganizationId]        INT            NULL,
    [CreatedBy]             INT            CONSTRAINT [df_mst_MasterPaymentTypes_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_mst_MasterPaymentTypes_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_mst_MasterPaymentTypes_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_mst_MasterPaymentTypes_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [AssociatedEntity]      NVARCHAR (255) DEFAULT (N'') NOT NULL,
    CONSTRAINT [PK_MasterPaymentTypes] PRIMARY KEY CLUSTERED ([MasterPaymentTypeId] ASC)
);



