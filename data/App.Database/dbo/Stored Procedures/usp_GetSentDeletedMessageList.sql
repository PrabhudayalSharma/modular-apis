   --[dbo].[usp_GetSentDeletedMessageList] 1,''         
CREATE   PROCEDURE [dbo].[usp_GetSentDeletedMessageList]
    @UserId INT,
    @SearchText NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Retrieve deleted messages sent by the user with sender and recipient names
    SELECT
        m.Id AS MessageId,
		(SELECT u.FirstName + ' ' + u.LastName
         FROM org.[User] u
         WHERE u.UserId = mr.ToUserID AND u.IsActive = 1) AS ToName,
		 (SELECT u.ProfileImage
         FROM org.[User] u
         WHERE u.UserId = m.FromUserID AND u.IsActive = 1) AS Thumbnail,
		 [dbo].[udf_DecryptText](m.Guid, m.Subject) AS Subject,
		 m.MessageDate,
		 (SELECT u.FirstName + ' ' + u.LastName
         FROM org.[User] u
         WHERE u.UserId = m.FromUserID AND u.IsActive = 1) AS FromName,
		 [dbo].[udf_DecryptText](m.Guid,m.Text) AS Text,
		 CASE
            WHEN m.ParentMessageId IS NULL OR m.ParentMessageId = 0 THEN m.Id
            ELSE m.ParentMessageId
        END AS ParentMessageId
    FROM dbo.Message m
    INNER JOIN dbo.MessageRecepient mr ON m.Id = mr.MessageId
    WHERE m.FromUserID = @UserId
      AND m.IsDeleted = 1
      AND (@SearchText IS NULL 
           OR LOWER([dbo].[udf_DecryptText](m.Guid, m.Subject)) LIKE '%' + LOWER(@SearchText) + '%' 
           OR LOWER([dbo].[udf_DecryptText](m.Guid, m.Text)) LIKE '%' + LOWER(@SearchText) + '%')
    ORDER BY m.MessageDate DESC;
END;