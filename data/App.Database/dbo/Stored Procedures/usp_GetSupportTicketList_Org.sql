CREATE   PROCEDURE [dbo].[usp_GetSupportTicketList_Org]  
    @PageNumber INT = 1,    
    @PageSize INT = 10,    
    @SearchText NVARCHAR(255) = NULL,    
    @OrganizationId INT = NULL,    
    @StartDate DATETIME = NULL,    
    @EndDate DATETIME = NULL,    
    @CategoryId INT = NULL,    
    @ContactUserId INT = NULL,    
    @Status INT = NULL,    
    @SortColumn VARCHAR(100) = 'CreatedOn',    
    @SortOrder VARCHAR(10) = 'DESC',    
    @UserRole NVARCHAR(50) = NULL  
AS    
BEGIN    
      
    SELECT     
        ticket.SupportTicketId,    
        ticket.TicketNumber,    
        ticket.OrganizationId,  
        REPLACE(CONVERT(NVARCHAR(100), ticket.CategoryId), '_', ' ') AS Category,    
        CONVERT(NVARCHAR(100), ticket.PriorityId) AS PriorityId,    
        REPLACE(CONVERT(NVARCHAR(100), ticket.StatusId), '_', ' ') AS StatusId,    
        ticket.IsRead,    
        ticket.CreatedOn,    
        ticket.ContactPersonName AS [User],    
        ticket.IsSuperAdmin,
        ticket.IsActive,  
        COUNT(CASE WHEN ticket.IsActive = 1 THEN 1 END) OVER() AS TotalRecords  -- Count only active tickets
    INTO #TempTickets    
    FROM     
        spt.[SupportTicket] ticket    
    WHERE     
        ticket.IsDeleted = 0     
        AND (@OrganizationId IS NULL OR ticket.OrganizationId = @OrganizationId)  
        AND (    
            (@StartDate IS NULL OR ticket.CreatedOn >= @StartDate)    
            AND (@EndDate IS NULL OR ticket.CreatedOn <= @EndDate)    
            AND (@CategoryId IS NULL OR ticket.CategoryId = @CategoryId)                
            AND (@Status IS NULL OR ticket.StatusId = @Status)    
        )
        AND (
            (@UserRole IS NULL OR (@UserRole = 'SuperAdmin' AND ticket.IsSuperAdmin = 1))
            OR (@UserRole <> 'SuperAdmin')  
        )
        AND ticket.IsActive = 1  

     
    SELECT     
        *    
    FROM     
        #TempTickets    
    ORDER BY     
        CASE WHEN @SortColumn = 'TicketNumber' AND @SortOrder = 'asc' THEN TicketNumber END ASC,    
        CASE WHEN @SortColumn = 'TicketNumber' AND @SortOrder = 'desc' THEN TicketNumber END DESC,    
        CASE WHEN @SortColumn = 'CreatedOn' AND @SortOrder = 'asc' THEN CreatedOn END ASC,
        CASE WHEN @SortColumn = 'CreatedOn' AND @SortOrder = 'desc' THEN CreatedOn END DESC
    OFFSET (@PageNumber - 1) * @PageSize ROWS    
    FETCH NEXT @PageSize ROWS ONLY;    
    
    -- Clean up    
    DROP TABLE #TempTickets;    
END;