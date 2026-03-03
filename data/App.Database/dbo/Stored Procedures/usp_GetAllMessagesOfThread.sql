---exec [dbo].[usp_GetAllMessagesOfThread] 1,0,1048,1 
CREATE   PROCEDURE [dbo].[usp_GetAllMessagesOfThread]  
  @Id INT = 0,   -- It may be staff or patient      
  @ParentMessageId INT = 0,      
  @OrganizationID INT = 0      
AS      
BEGIN      
    DECLARE @TotalRecords DECIMAL;

    -- Total records      
    SET @TotalRecords = (
        SELECT COUNT(MSGR.ID)      
        FROM MessageRecepient MSGR      
        INNER JOIN dbo.[Message] MSG ON MSGR.MessageID = MSG.id 
                                       AND MSG.IsDeleted = 0 
                                       AND MSG.OrganizationID = @OrganizationID 
                                       AND (MSG.Id = @ParentMessageId OR MSG.ParentMessageId = @ParentMessageId)      
        WHERE MSGR.ToUserId = @Id AND MSGR.IsDeleted = 0 OR MSG.FromUserID = @Id      
    );
 
    SELECT MSGR.MessageId,      
           UFrom.FirstName + ' ' + UFrom.LastName AS FromName,      
           UTo.FirstName + ' ' + UTo.LastName AS ToName,      
           UFrom.ProfileImage AS Thumbnail,      
           CASE WHEN UFrom.UserId = @Id THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS IsStaff,     
           dbo.udf_DecryptText(MSG.Guid, MSG.Subject) AS Subject,  
           dbo.udf_DecryptText(MSG.Guid, MSG.Text) AS Text,  
           MSGR.MessageDate,      
           MSGR.Unread,      
           CASE WHEN UFrom.UserId = @Id THEN MSG.IsFavourite ELSE MSGR.IsFavourite END AS IsFavourite,      
           MSG.ParentMessageID,      
           STUFF(      
               (SELECT ', ' + CONVERT(VARCHAR(100), MSGD.Name, 120)      
                FROM [MessageDocuments] MSGD      
                WHERE MSGR.MessageId = MSGD.MessageId      
                FOR XML PATH (''))      
               , 1, 1, '') AS AttachedDocs,      
           CASE WHEN UFrom.UserId = @Id THEN CAST(0 AS BIT) ELSE CAST(1 AS BIT) END AS FromInbox,      
           @TotalRecords AS TotalRecords      
    FROM MessageRecepient MSGR      
    INNER JOIN [Message] MSG ON MSGR.MessageID = MSG.id 
                               AND MSG.IsDeleted = 0  
                               AND MSG.OrganizationID = @OrganizationID 
                               AND (MSG.Id = @ParentMessageId OR MSG.ParentMessageId = @ParentMessageId)      
    LEFT JOIN org.[User] UFrom ON MSG.FromUserID = UFrom.UserId      
    LEFT JOIN org.[User] UTo ON MSGR.ToUserId = UTo.UserId      
    WHERE MSGR.ToUserId = @Id AND MSGR.IsDeleted = 0 OR MSG.FromUserID = @Id;      
END;