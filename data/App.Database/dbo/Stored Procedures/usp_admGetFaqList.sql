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

select * from  [dbo].[MasterFAQs]


End