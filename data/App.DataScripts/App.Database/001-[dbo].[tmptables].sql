CREATE TABLE [dbo].[tmptables] (
    [id]                    INT            IDENTITY (1, 1) NOT NULL,
    [Rolename]              VARCHAR (50)   NULL,
    [Module]                VARCHAR (150)  NULL,
    [Screen]                VARCHAR (150)  NULL,
    [CreatedBy]             INT            CONSTRAINT [df_dbo_tmptables_CreatedBy] DEFAULT ((0)) NOT NULL,
    [CreatedIpAddress]      NVARCHAR (MAX) NULL,
    [CreatedOn]             DATETIME2 (7)  CONSTRAINT [df_dbo_tmptables_CreatedOn] DEFAULT (getutcdate()) NOT NULL,
    [DeletedBy]             INT            NULL,
    [DeletedIpAddress]      NVARCHAR (MAX) NULL,
    [DeletedOn]             DATETIME2 (7)  NULL,
    [IsActive]              BIT            CONSTRAINT [df_dbo_tmptables_IsActive] DEFAULT ((1)) NOT NULL,
    [IsDeleted]             BIT            CONSTRAINT [df_dbo_tmptables_IsDeleted] DEFAULT ((0)) NOT NULL,
    [LastModifiedBy]        INT            NULL,
    [LastModifiedIpAddress] NVARCHAR (MAX) NULL,
    [LastModifiedOn]        DATETIME2 (7)  NULL
);
GO

SET IDENTITY_INSERT [dbo].[tmptables] ON 
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (1, N'Agency', N'Dashboard', N'Dashboard', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (2, N'Agency', N'Agency Essentials', N'Organizational Design', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (3, N'Agency', N'Agency Essentials', N'Coding/ Procedure', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (4, N'Agency', N'Agency Essentials', N'Payers', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (5, N'Agency', N'Team Members', N'Providers', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (6, N'Agency', N'Team Members', N'Staff', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (7, N'Agency', N'Clients', N'Manage Clients', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (8, N'Agency', N'Support Ticket', N'Support Ticket List', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (9, N'Agency', N'Appointments', N'Appointments', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (10, N'Agency', N'Billing', N'Submit Insurance Claims', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (11, N'Agency', N'Billing', N'Ledgers', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (12, N'Agency', N'Logs', N'Audit Logs', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (13, N'Agency', N'Logs', N'Login Logs', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (14, N'Agency', N'MailBox', N'MailBox', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (15, N'Agency', N'Search', N'ClientDetails', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (16, N'Provider', N'Dashboard', N'Dashboard', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (17, N'Provider', N'Team Members', N'Providers', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (18, N'Provider', N'Team Members', N'Staff', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (19, N'Provider', N'Support Ticket', N'Support Ticket List', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (20, N'Provider', N'Clients', N'Manage Clients', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (21, N'Provider', N'Appointments', N'Appointments', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (22, N'Provider', N'MailBox', N'MailBox', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (23, N'Provider', N'Search', N'ClientDetails', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (24, N'Patient', N'Dashboard', N'Dashboard', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (25, N'Patient', N'Intake Forms', N'Intake Forms', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (26, N'Patient', N'Release of Information', N'Release of Information', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (27, N'Patient', N'Preferences', N'Preferences', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (28, N'Patient', N'Consents', N'Consents', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (29, N'Patient', N'Treatment Documents', N'Treatment Documents', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (30, N'Patient', N'Screening Tools', N'Screening Tools', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (31, N'SuperAdmin', N'Dashboard', N'Dashboard', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (32, N'SuperAdmin', N'Organization', N'Manage Organization', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (33, N'SuperAdmin', N'Super Users', N'Super Admin', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (34, N'SuperAdmin', N'Databases', N'Databases', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (35, N'SuperAdmin', N'OnBoard', N'OnBoard Request', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
INSERT [dbo].[tmptables] ([id], [Rolename], [Module], [Screen], [CreatedBy], [CreatedIpAddress], [CreatedOn], [DeletedBy], [DeletedIpAddress], [DeletedOn], [IsActive], [IsDeleted], [LastModifiedBy], [LastModifiedIpAddress], [LastModifiedOn]) VALUES (36, N'External', N'External', N'External Organization Request - e4878ed7-ee28-43fa-818d-a61d961c1743', 0, NULL, CAST(N'2024-08-21T11:19:26.1166667' AS DateTime2), NULL, NULL, NULL, 1, 0, NULL, NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[tmptables] OFF
GO
