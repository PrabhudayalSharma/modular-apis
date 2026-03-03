--Use catalystBehvOrganization
--sp_helptext usp_GetClientDocumentInfo
CREATE      PROCEDURE [dbo].[usp_GetClientDocumentInfo]       
@clientId int  
,@documentypeId int  
,@pageNumber INT          
,@pageSize INT          
,@sortColumn VARCHAR(100) = 'LastModifiedOn'          
,@sortOrder VARCHAR(10) = ''          
,@searchText VARCHAR(250) = ''  
As          
Begin  
select * from   
(  
      SELECT       
              cd.ClientDocId,  
              cd.ClientId,      
              cd.DocumentTypeId,
			  md.DocumentName ,
              cd.OrgMemberUserId,  
              cd.DocumentExpirationDate,  
              cd.DocumentTitle,  
              cd.DocumentFrontImageUrl,
	
              cd.CreatedBy,cd. CreatedOn,cd.CreatedIpAddress,cd.LastModifiedBy,          
              isnull(cd.LastModifiedOn,cd.CreatedOn) LastModifiedOn,cd.LastModifiedIpAddress,cd.IsActive,          
              cd.IsDeleted,cd.DeletedBy,cd.DeletedOn,          
              cd.DeletedIpAddress,      
              COUNT(CASE WHEN cd.isactive = 1 THEN 1 END) OVER ()  AS totalrecords      
              FROM pat.ClientDocuments cd  
			  Left Join mst.MasterDocumentType md
			  on md.DocumentTypeId=cd.DocumentTypeId
              Where  ClientId=@clientId AND (@documentypeId = 0 OR cd.DocumentTypeId = @documentypeId OR @documentypeId IS NULL)  
) org   
  
where isnull(org.IsDeleted,0)=0           
        AND (  
  ( ISNULL(@searchText, '') <> '' and          
          (          
          ORG.DocumentTitle LIKE '%' + @searchText + '%'          
          OR ORG.DocumentName LIKE '%' + @searchText + '%'          
          --OR ORG.[UserName] LIKE '%' + @searchText + '%'          
          )          
        )           
         OR ISNULL(@searchText, '') = '')          
              
  ORDER BY (CASE WHEN @sortcolumn = 'DocumentTitle' AND @sortorder = 'asc' THEN org.DocumentTitle  END  ) ASC ,          
        (CASE WHEN @sortcolumn = 'DocumentTitle'   AND @sortorder = 'desc' THEN org.DocumentTitle  END  ) DESC  ,           
        (CASE WHEN @sortcolumn = 'DocumentTypeId' AND @sortorder = 'asc' THEN org.DocumentTypeId  END  ) ASC ,          
        (CASE WHEN @sortcolumn = 'DocumentTypeId' AND @sortorder = 'desc'  THEN org.DocumentTypeId  END ) DESC  ,   
        (CASE WHEN @sortcolumn = 'CreatedOn' AND @sortorder = 'asc' THEN org.CreatedOn  END ) ASC,   
        (CASE WHEN @sortcolumn = 'CreatedOn' AND @sortorder = 'desc' THEN org.CreatedOn  END ) DESC,          
        (CASE WHEN @sortcolumn = 'LastModifiedOn'  THEN org.[LastModifiedOn]  END ) DESC          
        offset @pagesize * (@pagenumber - 1) ROWS          
        FETCH NEXT @pagesize ROWS ONLY;       
  
End