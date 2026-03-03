      
--[dbo].[usp_GetDeleteMessageList] 12,''         
CREATE       PROCEDURE [dbo].[usp_GetDeleteMessageList]         
    @UserId INT,        
    @SearchText NVARCHAR(255)        
AS        
BEGIN        
    SET NOCOUNT ON;        
    -- Temporary table to hold deleted messages      
    CREATE TABLE #DeletedMessages (        
        MessageId INT,        
        ToUserID INT,        
        ToUserType INT,        
        MessageDate DATETIME,        
        Unread BIT,        
        IsFavourite BIT,        
        Subject NVARCHAR(MAX),        
        Text NVARCHAR(MAX),        
        FromUserID INT,        
        FromUserType INT        
    );        
    -- Insert deleted message data into #DeletedMessages      
    INSERT INTO #DeletedMessages (MessageId, ToUserID, ToUserType, MessageDate, Unread, IsFavourite, Subject, Text, FromUserID, FromUserType)        
    SELECT        
        mr.MessageId,        
        mr.ToUserID,        
        mr.ToUserType,        
        mr.MessageDate,        
        mr.Unread,        
        mr.IsFavourite,        
        m.Subject,        
        m.Text,        
        m.FromUserID,        
        m.FromUserType        
    FROM dbo.MessageRecepient mr        
    INNER JOIN dbo.Message m ON mr.MessageId = m.Id        
    WHERE mr.ToUserID = @UserId         
      AND mr.IsDeleted = 1;        
    -- Main select query to get details of deleted messages      
    SELECT        
        dm.MessageId,        
        -- Get recipient name      
        (SELECT u.FirstName + ' ' + u.LastName         
         FROM org.[User] u         
         WHERE u.UserId = dm.ToUserID AND u.IsActive = 1) AS ToName,      
        -- Set Thumbnail based on FromUserType, assuming ProfileImage in the User table      
        CASE         
            WHEN dm.FromUserType = u.RoleID THEN u.ProfileImage      
            ELSE ''   -- Default to empty if no match      
        END AS Thumbnail,        
        -- Decrypt subject and text      
        [dbo].[udf_DecryptText](me.Guid, dm.Subject) AS Subject,        
        dm.MessageDate,        
        -- Get sender name      
        (SELECT u.FirstName + ' ' + u.LastName         
         FROM org.[User] u         
         WHERE u.UserId = dm.FromUserID AND u.IsActive = 1) AS FromName,        
        -- Decrypt message text      
        [dbo].[udf_DecryptText](me.Guid, dm.Text) AS Text,        
        dm.Unread,        
        dm.IsFavourite,   
  CASE        
            WHEN me.ParentMessageId IS NULL OR me.ParentMessageId = 0 THEN dm.MessageId        
            ELSE me.ParentMessageId        
            END AS ParentMessageId  
        --dm.MessageId AS ParentMessageId        
    FROM #DeletedMessages dm        
    LEFT JOIN dbo.Message me ON dm.MessageId = me.Id        
    LEFT JOIN org.[User] u ON dm.FromUserID = u.UserId  -- Join with User table to get ProfileImage      
    ORDER BY dm.MessageDate DESC;        
    -- Clean up temporary table      
    DROP TABLE #DeletedMessages;        
END;