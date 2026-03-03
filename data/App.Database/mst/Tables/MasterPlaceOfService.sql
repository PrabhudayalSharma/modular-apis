CREATE TABLE [mst].[MasterPlaceOfService] (
    [PlaceOfServiceId]      INT            IDENTITY (1, 1) NOT NULL,
    [PlaceOfServiceName]    VARCHAR (200)  NOT NULL,
    [CreatedBy]             INT            CONSTRAINT [df_mst_MasterPlaceOfService_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_mst_MasterPlaceOfService_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [IsActive]              BIT            CONSTRAINT [df_mst_MasterPlaceOfService_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_mst_MasterPlaceOfService_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [OrganizationId]        INT            NULL,
    [PlaceOfServiceCode]    INT            NULL,
    [PlaceCode]             VARCHAR (255)  NULL,
    CONSTRAINT [PK_MasterPlaceOfService] PRIMARY KEY CLUSTERED ([PlaceOfServiceId] ASC)
);



