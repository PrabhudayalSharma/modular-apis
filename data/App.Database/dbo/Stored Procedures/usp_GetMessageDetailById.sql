--exec [dbo].[usp_GetMessageDetailById] 1049      
CREATE       PROCEDURE [dbo].[usp_GetMessageDetailById]       
    @MessageId INT        
AS        
BEGIN        
    SET NOCOUNT ON;        
        
    DECLARE @FromUserName NVARCHAR(255);        
    DECLARE @ToUserName NVARCHAR(255);        
    DECLARE @Thumbnail NVARCHAR(255);        
    DECLARE @Subject NVARCHAR(255);        
    DECLARE @Text NVARCHAR(MAX);        
    DECLARE @IsFavourite BIT;        
    DECLARE @ParentMessageId INT;        
    DECLARE @FromUserId INT;        
    DECLARE @ToUserId INT;        
    DECLARE @FromUserType INT;        
    DECLARE @ToUserType INT;        
    DECLARE @MessageDate DATETIME2(7);         
         
    SELECT         
        @FromUserId = m.FromUserID,        
        @ToUserId = r.ToUserID,        
        @ToUserType = r.ToUserType,        
        @MessageDate = m.MessageDate,        
        @Subject = [dbo].[udf_DecryptText](m.Guid, m.Subject),        
        @Text = [dbo].[udf_DecryptText](m.Guid, m.Text),        
        @IsFavourite = r.IsFavourite,        
        @ParentMessageId = ISNULL(m.ParentMessageId, m.Id),        
        @FromUserType = m.FromUserType        
    FROM         
        [dbo].[Message] m        
    JOIN         
 dbo.MessageRecepient r ON m.Id = r.MessageId        
    WHERE         
        m.Id = @MessageId;-- AND r.IsDeleted = 0;        
        
    IF @FromUserId IS NULL        
    BEGIN        
        -- Return a message not found response        
        SELECT         
            NULL AS MessageId,        
            NULL AS MessageDate,        
            NULL AS FromName,        
            NULL AS ToName,        
            NULL AS Thumbnail,        
            NULL AS IsStaff,        
            NULL AS Subject,        
            NULL AS Text,        
            NULL AS AttachedDocsName,    
            NULL AS AttachedDocs,        
            NULL AS FromUserId,        
            NULL AS FromUserType,        
            NULL AS ToUserId,        
            NULL AS ToUserType,        
            @MessageId AS ParentMessageId,        
            NULL AS IsFavourite;        
        RETURN;        
    END        
        
    -- Get the sender's name        
    SELECT         
        @FromUserName = CONCAT(u.FirstName, ' ', u.LastName)        
    FROM         
        org.[User] u        
    WHERE         
        u.UserId = @FromUserId;        
        
    SELECT         
        @ToUserName = CONCAT(u.FirstName, ' ', u.LastName)        
    FROM         
        org.[User] u        
    JOIN         
        MessageRecepient r ON u.UserId = r.ToUserID        
    WHERE         
        r.MessageId = @MessageId;        
        
    SELECT @Thumbnail = u.ProfileImage  
    FROM org.[User] u  
    WHERE u.RoleID = @FromUserType  AND u.UserId = @FromUserId;  
     
        
    SELECT         
        @MessageId AS MessageId,        
        @MessageDate AS MessageDate,        
        @FromUserName AS FromName,        
        @ToUserName AS ToName,        
        @Thumbnail AS Thumbnail,        
        CAST(0 AS BIT) AS IsStaff,         
        @Subject AS Subject,        
        @Text AS Text,        
        (SELECT STRING_AGG(md.Name, ', ')                 
  FROM dbo.MessageDocuments md                
  WHERE md.MessageId = @MessageId) AS AttachedDocsName,      
        (SELECT STRING_AGG(md.DocUrl, ', ')                 
  FROM dbo.MessageDocuments md                 
  WHERE md.MessageId = @MessageId) AS AttachedDocs,                
  @FromUserId AS FromUserId,        
        @FromUserType AS FromUserType,        
        @ToUserId AS ToUserId,        
        @ToUserType AS ToUserType,        
        @MessageId AS ParentMessageId,        
        @IsFavourite AS IsFavourite;        
END;