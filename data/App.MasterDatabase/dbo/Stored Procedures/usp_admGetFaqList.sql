Create   procedure dbo.usp_admGetFaqList
 @pageNumber INT   =1 
,@pageSize INT    =10
,@sortColumn VARCHAR(100) = 'LastModifiedOn'    
,@sortOrder VARCHAR(10) = ''    
,@searchText VARCHAR(250) = '' 
as
Begin
Set Nocount on  
Set Transaction Isolation Level Read Uncommitted; 

select *,COUNT(CASE WHEN isactive = 1 THEN 1 END) OVER () AS TotalRecord  from  [dbo].[MasterFAQs]
where  isnull(isDeleted,0)=0 and
  (( ISNULL(@searchText, '') <> '' and    
   (    
   Question LIKE '%' + @searchText + '%'    
   OR Answer LIKE '%' + @searchText + '%'       
   )    
  )     
  OR ISNULL(@searchText, '') = '')    
ORDER BY (CASE WHEN @sortcolumn = 'Question' AND @sortorder = 'asc' THEN Question  END  ) ASC ,    
(CASE WHEN @sortcolumn = 'Question'   AND @sortorder = 'desc' THEN Question  END  ) DESC  ,     
(CASE WHEN @sortcolumn = 'Answer' AND @sortorder = 'asc' THEN Answer  END  ) ASC ,    
(CASE WHEN @sortcolumn = 'Answer' AND @sortorder = 'desc'  THEN Answer  END ) DESC  ,  
(CASE WHEN @sortcolumn = 'LastModifiedOn'  THEN [LastModifiedOn]  END ) DESC    
offset @pagesize * (@pagenumber - 1) ROWS    
FETCH NEXT @pagesize ROWS ONLY;

End