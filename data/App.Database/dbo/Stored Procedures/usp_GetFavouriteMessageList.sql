--exec [dbo].[usp_GetFavouriteMessageList] 1,''  
CREATE   PROCEDURE [dbo].[usp_GetFavouriteMessageList] 
    @UserId INT,  
    @SearchText NVARCHAR(255)   
AS  
BEGIN  
    SET NOCOUNT ON;  
  
    CREATE TABLE #MessageRecipients (  
        MessageId INT,  
        ToUserID INT,  
        ToUserType INT,  
        IsFavourite BIT,  
        MessageDate DATETIME,  
        Unread BIT  
    );  
  
    -- Get favourite messages for the user
    INSERT INTO #MessageRecipients (MessageId, ToUserID, ToUserType, IsFavourite, MessageDate, Unread)  
    SELECT  
        mr.MessageId,  
        mr.ToUserID,  
        mr.ToUserType,  
        mr.IsFavourite,  
        mr.MessageDate,  
        mr.Unread  
    FROM dbo.MessageRecepient mr  
    WHERE mr.ToUserID = @UserId   
      AND mr.IsDeleted = 0   
      AND mr.IsFavourite = 1;  
  
    DECLARE @MessageIds TABLE (MessageID INT);  
    INSERT INTO @MessageIds (MessageID)  
    SELECT DISTINCT MessageId FROM #MessageRecipients;  
  
    -- Get messages that match search text
    SELECT m.*   
    INTO #Messages  
    FROM dbo.Message m  
    WHERE m.Id IN (SELECT MessageID FROM @MessageIds)  
      AND (  
          m.Subject LIKE '%' + @SearchText + '%' OR  
          m.Text LIKE '%' + @SearchText + '%'  
      );  
  
    -- Final selection with Thumbnail from User table
    SELECT   
        mr.MessageId,  
        (SELECT u.FirstName + ' ' + u.LastName   
             FROM org.[User] u   
             WHERE u.UserId = mr.ToUserID AND u.IsActive = 1) AS ToName,  
        (SELECT u.ProfileImage   
             FROM org.[User] u   
             WHERE u.UserId = m.FromUserID AND u.IsActive = 1) AS Thumbnail,  
        [dbo].[udf_DecryptText](m.Guid, m.Subject) AS Subject,   
        mr.MessageDate,  
        (SELECT u.FirstName + ' ' + u.LastName   
             FROM org.[User] u   
             WHERE u.UserId = m.FromUserID AND u.IsActive = 1) AS FromName,  
        [dbo].[udf_DecryptText](m.Guid, m.Text) AS Text,   
        mr.Unread,  
        mr.IsFavourite  
    FROM #MessageRecipients mr  
    INNER JOIN #Messages m ON mr.MessageId = m.Id  
    ORDER BY mr.MessageDate DESC;  
  
    -- Clean up temporary tables
    DROP TABLE #MessageRecipients;  
    DROP TABLE #Messages;  
END;