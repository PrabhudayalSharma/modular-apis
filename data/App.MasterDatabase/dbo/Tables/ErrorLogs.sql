CREATE TABLE [dbo].[ErrorLogs] (
    [id]                INT            IDENTITY (1, 1) NOT NULL,
    [status_code]       INT            NOT NULL,
    [error_description] NVARCHAR (MAX) NULL,
    [inner_exception]   NVARCHAR (MAX) NULL,
    [source]            NVARCHAR (MAX) NULL,
    [stack_trace]       NVARCHAR (MAX) NULL,
    [error_time]        DATETIME2 (7)  NULL,
    [active]            BIT            NULL,
    [created_datetime]  DATETIME2 (7)  NOT NULL,
    [created_by]        INT            NOT NULL,
    [modified_datetime] DATETIME2 (7)  NULL,
    [modified_by]       INT            NULL,
    CONSTRAINT [PK_error_logs] PRIMARY KEY CLUSTERED ([id] ASC)
);

