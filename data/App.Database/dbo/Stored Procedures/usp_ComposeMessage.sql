CREATE   PROCEDURE [dbo].[usp_ComposeMessage]
    @OrganizationId INT,
    @UserId INT,
    @RoleId INT,
    @Subject NVARCHAR(MAX),
    @Text NVARCHAR(MAX),
    @IsFavourite BIT,
    @FromUserId INT,
    @FromUserType INT,
    @ParentMessageId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @currentDateTime DATETIME2 = GETUTCDATE();
    DECLARE @guid UNIQUEIDENTIFIER = NEWID();
    DECLARE @messageId INT;
    DECLARE @ErrorMessage NVARCHAR(4000);
    DECLARE @ErrorProcedure NVARCHAR(128);

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.Message 
        (
            OrganizationId,
            FromUserID,
            FromUserType,
            Subject,
            Text,
            IsFavourite,
            ParentMessageId,
            CreatedBy,
            CreatedOn,
            UserType,
            MessageDate,
            Guid
        )
        VALUES
        (
            @OrganizationId,
            @FromUserId,
            @FromUserType,
            [dbo].[udf_EncryptText](@guid, @Subject), 
            [dbo].[udf_EncryptText](@guid, @Text), 
            @IsFavourite,
            @ParentMessageId,
            @UserId,
            @currentDateTime,
            @RoleId,
            @currentDateTime,
            @guid
        );

        SET @messageId = SCOPE_IDENTITY();

        COMMIT TRANSACTION;

        SELECT 200 AS Status, 'Message composed successfully.' AS [Message], '' AS ErrorDetail, @messageId AS MessageId;

    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;

        SET @ErrorMessage = ERROR_MESSAGE();
        SET @ErrorProcedure = ERROR_PROCEDURE();

        SELECT 500 AS Status, CONCAT('An error occurred in procedure ', @ErrorProcedure, ': ', @ErrorMessage) AS [Message], '' AS ErrorDetail;
    END CATCH;
END;