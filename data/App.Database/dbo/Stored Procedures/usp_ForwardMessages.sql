--exec [dbo].[usp_ForwardMessages] 1026  
CREATE    PROCEDURE [dbo].[usp_ForwardMessages]  
    @MessageId INT  
AS  
BEGIN  
    SET NOCOUNT ON;  
  
    DECLARE @ForwardMessageDetailModel TABLE (  
        MessageId INT,  
        MessageDate DATETIME,  
        ToUserId INT,  
        FromName NVARCHAR(255),  
        ToName NVARCHAR(255),  
        FromUserId INT,  
        Subject NVARCHAR(MAX),  
        Text NVARCHAR(MAX),  
        ParentMessageId INT,  
        ForwardReply NVARCHAR(MAX),  
        FromUserType INT,  
        ToUserType INT  
    );  
  
    DECLARE @MessageDetailModel TABLE (  
        MessageId INT,  
        MessageDate DATETIME,  
        FromName NVARCHAR(255),  
        ToName NVARCHAR(255),  
        Thumbnail NVARCHAR(255),  
        IsStaff BIT,  
        Subject NVARCHAR(MAX),  
        Text NVARCHAR(MAX),  
        AttachedDocs NVARCHAR(MAX),  
        AttachedDocument VARBINARY(MAX),  
        FromUserId INT,  
        ToUserId INT,  
        IsFavourite BIT,  
        ParentMessageId INT,  
        FromUserType INT,  
        ToUserType INT  
    );  
  
    DECLARE @found BIT = 0;  
      
 DECLARE @MessageRecipients TABLE (MessageId INT, ToUserID INT, IsFavourite BIT);  
    INSERT INTO @MessageRecipients  
    SELECT MessageId, ToUserID, IsFavourite  
    FROM MessageRecepient  
    WHERE MessageId = @MessageId AND IsDeleted = 0 AND IsActive = 1;  
  
    IF NOT EXISTS (SELECT 1 FROM @MessageRecipients)  
    BEGIN  
        SELECT 'Message not found' AS Status, 404 AS StatusCode;  
        RETURN;  
    END  
  
    DECLARE @Messages TABLE (Id INT, FromUserID INT, FromUserType INT, MessageDate DATETIME, Subject NVARCHAR(MAX), Text NVARCHAR(MAX), ParentMessageId INT);  
    INSERT INTO @Messages  
    SELECT Id, FromUserID, FromUserType, MessageDate, Subject, Text, ParentMessageId  
    FROM Message  
    WHERE Id = @MessageId;  
  
    DECLARE @FromUser TABLE (UserId INT, FirstName NVARCHAR(100), LastName NVARCHAR(100));  
    DECLARE @ToUser TABLE (UserId INT, FirstName NVARCHAR(100), LastName NVARCHAR(100));  
  
    INSERT INTO @FromUser  
    SELECT UserId, FirstName, LastName FROM org.[User] WHERE UserId = (SELECT TOP 1 FromUserID FROM @Messages);  
  
    INSERT INTO @ToUser  
    SELECT UserId, FirstName, LastName FROM org.[User] WHERE UserId = (SELECT TOP 1 ToUserID FROM @MessageRecipients);  
  
    -- Build From and To User Names  
    DECLARE @FromUserName NVARCHAR(255) = (SELECT TOP 1 FirstName + ' ' + LastName FROM @FromUser);  
    DECLARE @ToUserName NVARCHAR(255) = (SELECT TOP 1 FirstName + ' ' + LastName FROM @ToUser);  
  
    -- Insert data into @MessageDetailModel  
    INSERT INTO @MessageDetailModel (  
        MessageId, MessageDate, FromName, ToName, Thumbnail, IsStaff, Subject, Text, AttachedDocs, AttachedDocument,  
        FromUserId, ToUserId, IsFavourite, ParentMessageId, FromUserType, ToUserType  
    )  
    SELECT   
        m.Id,  
        m.MessageDate,  
        @FromUserName,  
        @ToUserName,  
        CASE   
		        WHEN m.FromUserType = u.RoleID THEN u.ProfileImage  
            ELSE ''   
        END AS Thumbnail,  
        0 AS IsStaff,  
         [dbo].[udf_DecryptText](m.Guid, m.Subject) AS Subject,   
         [dbo].[udf_DecryptText](m.Guid, m.Text) AS Text,   
        '' AS AttachedDocs,  
        NULL AS AttachedDocument,  
        m.FromUserID,  
        r.ToUserID,  
        r.IsFavourite,  
        ISNULL(m.ParentMessageId, m.Id),  
        m.FromUserType,  
        r.ToUserType  
    FROM   
        dbo.Message m  
    LEFT JOIN dbo.MessageRecepient r ON r.MessageId = m.Id  
    LEFT JOIN org.[User] u ON m.FromUserType = u.RoleID;
    INSERT INTO @ForwardMessageDetailModel (  
        MessageId, MessageDate, ToUserId, FromName, ToName, FromUserId, Subject, Text, ParentMessageId, ForwardReply, FromUserType, ToUserType  
    )  
    SELECT   
        MessageId,  
        MessageDate,  
        ToUserId,  
        FromName,  
        ToName,  
        FromUserId,  
        Subject,  
        Text,  
        NULL AS ParentMessageId,  
        'Fwd: ' + CHAR(13) + CHAR(10) +  
        'From: ' + FromName + CHAR(13) + CHAR(10) +  
        'Date: ' + CONVERT(NVARCHAR, MessageDate, 120) + CHAR(13) + CHAR(10) + CHAR(13) + CHAR(10) +  
        'Message: ' + CHAR(13) + CHAR(10) + Text AS ForwardReply,  
        FromUserType,  
        ToUserType  
    FROM @MessageDetailModel;  
  
    SET @found = 1;  
  
    IF @found = 1  
    BEGIN  
        SELECT * FROM @ForwardMessageDetailModel;  
        SELECT 'Message found' AS Status, 200 AS StatusCode;  
    END  
    ELSE  
    BEGIN  
        SELECT 'Message not found' AS Status, 404 AS StatusCode;  
    END  
END;