CREATE TABLE [pat].[ClientInsuranceAndSubscriberInfo] (
    [ClientInsuranceAndSubscriberInfoId]         INT            IDENTITY (1, 1) NOT NULL,
    [ClientId]                                   INT            NOT NULL,
    [InsuranceCompanyName]                       NVARCHAR (MAX) NOT NULL,
    [InsuranceCompanyAddress]                    NVARCHAR (MAX) NOT NULL,
    [InsuranceIssueDate]                         DATETIME2 (7)  NULL,
    [InsuranceGroupName]                         NVARCHAR (MAX) NOT NULL,
    [InsurancePlanName]                          NVARCHAR (MAX) NOT NULL,
    [InsuranceIdNumber]                          NVARCHAR (MAX) NOT NULL,
    [PrimaryInsuranceNotes]                      NVARCHAR (MAX) NOT NULL,
    [IsClientAndInsuredPersonSame]               BIT            NULL,
    [InsuredPersonDetailsInsuredPersonId]        INT            NULL,
    [InsuranceFrontImageUrl]                     NVARCHAR (MAX) NOT NULL,
    [InsuranceBackImageUrl]                      NVARCHAR (MAX) NOT NULL,
    [ClientInsurancesInfoClientInsurancesInfoId] INT            NULL,
    [CreatedBy]                                  INT            CONSTRAINT [df_org_ClientInsuranceAndSubscriberInfo_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedOn]                                  DATETIME2 (7)  CONSTRAINT [df_org_ClientInsuranceAndSubscriberInfo_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [CreatedIpAddress]                           NVARCHAR (MAX) NULL,
    [LastModifiedBy]                             INT            NULL,
    [LastModifiedOn]                             DATETIME2 (7)  NULL,
    [LastModifiedIpAddress]                      NVARCHAR (MAX) NULL,
    [IsActive]                                   BIT            CONSTRAINT [df_org_ClientInsuranceAndSubscriberInfo_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]                                  BIT            CONSTRAINT [df_org_ClientInsuranceAndSubscriberInfo_IsDeleted] DEFAULT ((0)) NOT NULL,
    [DeletedBy]                                  INT            NULL,
    [DeletedOn]                                  DATETIME2 (7)  NULL,
    [DeletedIpAddress]                           NVARCHAR (MAX) NULL,
    [InsuranceEndDate]                           DATETIME2 (7)  NULL,
    [InsuranceID]                                NVARCHAR (MAX) NOT NULL,
    [InsuranceTypeId]                            INT            DEFAULT ((0)) NOT NULL,
    [Coinsurance]                                NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [Copay]                                      NVARCHAR (MAX) DEFAULT (N'') NOT NULL,
    [Deductible]                                 BIT            DEFAULT (CONVERT([bit],(0))) NOT NULL,
    [InsuranceCompanyId]                         INT            DEFAULT ((0)) NOT NULL,
    [ShowInsuredPerson]                          BIT            NULL,
    [VersionId]                                  INT            NULL,
    [Guid]                                       NVARCHAR (100) NULL,
    CONSTRAINT [PK_ClientInsuranceAndSubscriberInfo] PRIMARY KEY CLUSTERED ([ClientInsuranceAndSubscriberInfoId] ASC)
);








GO
CREATE NONCLUSTERED INDEX [IX_ClientInsuranceAndSubscriberInfo_InsuredPersonDetailsInsuredPersonId]
    ON [pat].[ClientInsuranceAndSubscriberInfo]([InsuredPersonDetailsInsuredPersonId] ASC);

