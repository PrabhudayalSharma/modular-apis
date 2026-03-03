--exec [dbo].[usp_GetAllInboxData] 12    
CREATE   PROCEDURE [dbo].[usp_GetAllInboxData]       
    @UserId INT,      
    @SearchText NVARCHAR(255) = NULL      
AS      
BEGIN      
    SET NOCOUNT ON;      
      
    -- Temporary table to hold the results      
    DECLARE @InboxData TABLE (      
        MessageId INT,      
        FromName NVARCHAR(255),      
        ToName NVARCHAR(255),      
        Thumbnail NVARCHAR(255),      
        Subject NVARCHAR(MAX),      
        Text NVARCHAR(MAX),      
        MessageDate DATETIME,      
        Unread BIT,      
        IsFavourite BIT,      
        AttachedDocs NVARCHAR(MAX),      
        ParentMessageId INT      
    );      
      
    ;WITH CTE_InboxData AS (      
        SELECT       
            mr.MessageId,      
            (SELECT u.FirstName + ' ' + u.LastName       
             FROM org.[User] u       
             WHERE u.UserId = m.FromUserID AND u.IsActive = 1) AS FromName,      
      
            (SELECT u.FirstName + ' ' + u.LastName       
             FROM org.[User] u       
             WHERE u.UserId = mr.ToUserID AND u.IsActive = 1) AS ToName,      
      
            -- Handle thumbnail selection based on RoleID      
            (SELECT u.ProfileImage       
             FROM org.[User] u       
             WHERE u.RoleID = m.FromUserType AND u.UserId = m.FromUserID) AS Thumbnail,      
      
            [dbo].[udf_DecryptText](m.Guid, m.Subject) AS Subject,       
            [dbo].[udf_DecryptText](m.Guid, m.Text) AS Text,       
            mr.MessageDate,      
            mr.Unread,      
            mr.IsFavourite,      
            ISNULL(m.ParentMessageId, mr.MessageId) AS ParentMessageId      
        FROM       
            dbo.MessageRecepient mr      
            INNER JOIN dbo.Message m ON mr.MessageId = m.Id            
        WHERE       
            mr.ToUserID = @UserId      
            AND mr.IsDeleted = 0      
            AND mr.IsActive = 1      
    )      
          
    INSERT INTO @InboxData       
    SELECT       
        c.MessageId,      
        c.FromName,      
        c.ToName,      
        c.Thumbnail,      
        c.Subject,      
        c.Text,      
        c.MessageDate,      
        c.Unread,      
        c.IsFavourite,      
        -- Aggregate document URLs using STRING_AGG      
        (SELECT STRING_AGG(md.DocUrl, ', ')       
         FROM dbo.MessageDocuments md       
         WHERE md.MessageId = c.MessageId) AS AttachedDocs,      
        CASE 
    WHEN c.ParentMessageId IS NULL OR c.ParentMessageId = 0 THEN c.MessageId
    ELSE c.ParentMessageId
END AS ParentMessageId
    FROM CTE_InboxData c;      
      
    IF @SearchText IS NOT NULL AND LEN(@SearchText) > 0      
    BEGIN      
        SET @SearchText = '%' + LOWER(@SearchText) + '%';      
        DELETE FROM @InboxData      
        WHERE LOWER(FromName + Subject) NOT LIKE @SearchText;      
    END      
      
    -- Final Select      
    SELECT       
        MessageId,      
        FromName,      
        ToName,      
        Thumbnail,      
        Subject,      
        Text,      
        MessageDate,      
        Unread,      
        IsFavourite,      
        AttachedDocs,      
        ParentMessageId      
    FROM       
        @InboxData      
    ORDER BY       
        MessageDate DESC;      
END;