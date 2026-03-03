---exec [dbo].[usp_GetSentMessageData] 1    
CREATE   PROCEDURE [dbo].[usp_GetSentMessageData]     
    @UserId INT,    
    @SearchText NVARCHAR(255) = NULL    
AS    
BEGIN    
    SET NOCOUNT ON;    
    
    CREATE TABLE #InboxData (    
        MessageId INT,    
        FromName NVARCHAR(255),    
        ToName NVARCHAR(255),    
        Thumbnail NVARCHAR(255),    
        Subject NVARCHAR(MAX),    
        MessageDate DATETIME,    
        Text NVARCHAR(MAX),    
        Unread BIT,    
        IsFavourite BIT,    
        AttachedDocs NVARCHAR(MAX),    
        ParentMessageId INT    
    );    
    
    INSERT INTO #InboxData (MessageId, FromName, ToName, Thumbnail, Subject, MessageDate, Text,     
                             Unread, IsFavourite, AttachedDocs, ParentMessageId)    
    SELECT    
        m.Id,    
        -- Fetch sender's name    
        (SELECT u.FirstName + ' ' + u.LastName     
         FROM org.[User] u     
         WHERE u.UserId = m.FromUserID AND u.IsActive = 1) AS FromName,    
    
        -- Fetch recipient's name    
        (SELECT u.FirstName + ' ' + u.LastName     
         FROM org.[User] u     
         WHERE u.UserId = mr.ToUserID AND u.IsActive = 1) AS ToName,    
    
        -- Fetch Thumbnail from the org.[User] table based on RoleID matching ToUserType    
        (SELECT u.ProfileImage     
         FROM org.[User] u     
         WHERE u.RoleID = mr.ToUserType AND u.UserId = mr.ToUserID) AS Thumbnail,    
    
        [dbo].[udf_DecryptText](m.Guid, m.Subject) AS Subject,     
        m.MessageDate,    
        [dbo].[udf_DecryptText](m.Guid, m.Text) AS Text,     
        mr.Unread,    
        m.IsFavourite,    
    
        -- Aggregate document URLs using STRING_AGG    
        (SELECT STRING_AGG(md.DocUrl, ', ')     
         FROM dbo.MessageDocuments md     
         WHERE md.MessageId = m.Id) AS AttachedDocs,    
    
        ISNULL(m.Id, m.ParentMessageId) AS ParentMessageId    
    FROM dbo.Message m    
    INNER JOIN dbo.MessageRecepient mr ON m.Id = mr.MessageId    
    WHERE     
        m.FromUserID = @UserId     
        AND m.IsDeleted = 0    
        AND m.IsActive = 1    
    
    -- Apply search filter if provided    
    IF @SearchText IS NOT NULL AND @SearchText <> ''    
    BEGIN    
        DELETE FROM #InboxData    
        WHERE (ToName + ' ' + Subject) NOT LIKE '%' + @SearchText + '%';    
    END    
    
    -- Return results    
    SELECT * FROM #InboxData    
    ORDER BY MessageDate DESC;    
    
    -- Clean up    
    DROP TABLE #InboxData;    
END;