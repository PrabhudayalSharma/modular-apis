CREATE     PROCEDURE [dbo].[usp_GetSupportTicketDetails]    
    @SupportTicketId INT    
AS    
BEGIN    
    -- Retrieve all required details using JOINs    
    SELECT     
        t.SupportTicketId,    
        t.OrganizationId,            
        t.TicketNumber,    
        t.Subject,    
        t.CategoryId,            
        t.PriorityId ,    
        t.StatusId,    
        t.TypeId,    
        t.IsRead,    
        t.CreatedOn,  
   t.ContactPersonName,    
        t.ContactPersonEmail,    
        t.ContactPersonPhone ,  
		t.IsSuperAdmin,
        a.SupportTicketActivityId,    
        a.Content  
          
    FROM     
        spt.[SupportTicket] t    
    LEFT JOIN     
        spt.[SupportTicketActivity] a ON t.SupportTicketId = a.SupportTicketId            
    WHERE     
        t.SupportTicketId = @SupportTicketId    
        AND t.IsDeleted = 0;    
    
     -- Retrieve the support ticket documents    
    SELECT     
        d.SupportTicketDocumentId,    
        d.DocumentName,    
        d.TicketDocumentUrl                  
    FROM     
        spt.[SupportTicketDocument] d    
    WHERE     
        d.SupportTicketId = @SupportTicketId;    
    
    
END