--exec GetInboxAndSentMessageListOfUser 1,1,1,100  
CREATE   PROCEDURE GetInboxAndSentMessageListOfUser   
    @UserId INT,  
    @UserType INT,  
    @PageNumber INT = 1,  
    @PageSize INT = 10,  
    @SearchText NVARCHAR(255) = NULL,  
    @SortField NVARCHAR(50) = 'Date',  
    @SortDirection NVARCHAR(4) = 'desc'  
AS  
BEGIN  
    SET NOCOUNT ON;  

    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;  

    -- Declare table to store message data
    DECLARE @MessageRecipientIds TABLE (MessageId INT);  
    DECLARE @Messages TABLE (  
        MessageId INT,  
        FromUserID INT,  
        FromUserType INT,  
        Guid UNIQUEIDENTIFIER,  
        Subject NVARCHAR(255),  
        MessageDate DATETIME,  
        Text NVARCHAR(MAX),  
        IsFavourite BIT,  
        ParentMessageId INT  
    );  

    -- Fetch all message recipient data for the user  
    INSERT INTO @MessageRecipientIds (MessageId)  
    SELECT mr.MessageId  
    FROM dbo.MessageRecepient mr  
    WHERE mr.ToUserID = @UserId AND mr.ToUserType = @UserType AND mr.IsDeleted = 0;  

    -- Fetch messages that the user has sent and received, including the Guid column  
    INSERT INTO @Messages (MessageId, FromUserID, FromUserType, Guid, Subject, MessageDate, Text, IsFavourite, ParentMessageId)  
    SELECT m.Id, m.FromUserID, m.FromUserType, m.Guid, m.Subject, m.MessageDate, m.Text, m.IsFavourite, m.ParentMessageId  
    FROM dbo.Message m  
    WHERE m.Id IN (SELECT MessageId FROM @MessageRecipientIds) OR (m.FromUserID = @UserId AND m.FromUserType = @UserType);  

    -- CTE to handle the FromName calculation and include total record count  
    ;WITH MessageData AS (  
        SELECT   
            m.MessageId,  
            (SELECT u.FirstName + ' ' + u.LastName   
             FROM org.[User] u   
             WHERE u.UserId = m.FromUserID AND u.IsActive = 1) AS FromName,  
            [dbo].[udf_DecryptText](m.Guid, m.Subject) AS Subject,   
            m.MessageDate,  
            [dbo].[udf_DecryptText](m.Guid, m.Text) AS Text,   
            -- Thumbnail based on FromUserType
            CASE     
                WHEN m.FromUserType = 4 THEN (SELECT ImageUrl FROM pat.ClientInfo WHERE ClientId = m.FromUserID)   -- Client
                WHEN m.FromUserType = 3 THEN (SELECT ImageUrl FROM org.OrgMemberInfo WHERE OrgMemberId = m.FromUserID)  -- Member
                WHEN m.FromUserType = 1 THEN (SELECT ImagePath FROM CatalystBehvMaster.dbo.OrganizationsDetail WHERE OrganizationId = m.FromUserID) -- Organization
                ELSE ''   -- Default to empty if no match
            END AS Thumbnail, 
            mr.Unread,  
            m.IsFavourite,  
            COALESCE(m.ParentMessageId, m.MessageId) AS ParentMessageId,  
            COUNT(*) OVER() AS TotalRecords -- Adding total record count as a column  
        FROM @Messages m  
        LEFT JOIN org.[User] u ON m.FromUserID = u.UserId AND u.IsActive = 1  -- Ensure active user
        LEFT JOIN dbo.MessageRecepient mr ON m.MessageId = mr.MessageId AND mr.ToUserID = @UserId  
        WHERE (@SearchText IS NULL OR (m.Subject + m.Text) LIKE '%' + @SearchText + '%')  
    )  

    -- Final query with pagination  
    SELECT *   
    FROM MessageData  
    ORDER BY   
        CASE WHEN @SortField = 'Sender' AND @SortDirection = 'asc' THEN FromName END ASC,  
        CASE WHEN @SortField = 'Sender' AND @SortDirection = 'desc' THEN FromName END DESC,  
        CASE WHEN @SortField = 'Date' AND @SortDirection = 'asc' THEN MessageDate END ASC,  
        CASE WHEN @SortField = 'Date' AND @SortDirection = 'desc' THEN MessageDate END DESC,  
        CASE WHEN @SortField = 'Subject' AND @SortDirection = 'asc' THEN Subject END ASC,  
        CASE WHEN @SortField = 'Subject' AND @SortDirection = 'desc' THEN Subject END DESC  
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;  
END;