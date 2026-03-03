Create   procedure dbo.usp_admSaveFaqDetails
@MasterFAQId int =0,
@Question varchar(2000),
@Answer varchar(max),
@IsActive bit=1,
@userId int=1,
@IpAddress nvarchar(200)=null,
@Action varchar(1)=''
as
Begin
Set Nocount On
Declare @current_date datetime2=getutcdate();

Declare @tablename varchar(200)='[dbo].[MasterFAQs]',
@Screen varchar(200)='FAQ',
@oldvalues NVARCHAR(MAX) ='',
@newvalues NVARCHAR(MAX) ='',
@uniquekey NVARCHAR(200)='MasterFAQId';

if(@Action ='A')
Begin

	if not exists (SELECT top 1 * from [dbo].[MasterFAQs] where 
		 Replace(Question,space(1),space(0))=Replace(@Question,space(1),space(0))
		and Replace(Answer,space(1),space(0))=Replace(@Answer,space(1),space(0))

	)
	Begin

		insert into [dbo].[MasterFAQs]
		(Question,Answer,CreatedBy,CreatedOn,CreatedIpAddress)
		select  @Question,@Answer,@UserId,@current_date,@IpAddress;

		set @MasterFAQId=scope_identity();
		 SELECT cast(1 as bit) IsSuccess, 'FAQ saved successfully.' AS [Message], '' AS ErrorDetail,@MasterFAQId As Data;           
      

	  set @newvalues=
		(
		select * from [dbo].[MasterFAQs] WHERE MasterFAQId=@MasterFAQId     FOR JSON PATH, INCLUDE_NULL_VALUES  
		)
     Begin Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename =@tablename,
			@Screen =@Screen,
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey =@uniquekey,
			@UserId =@UserId,
			@IpAddress=@IpAddress;
		End Try
 
		Begin Catch
		End Catch;


	End
	Else
	Begin
		 SELECT cast(0 as bit) IsSuccess, 'FAQ already exists' AS [Message], '' AS ErrorDetail,0 As Data;           
      
	End

End
Else if(@Action ='U')
Begin
  	if not exists (SELECT top 1 * from [dbo].[MasterFAQs] where 
		 Replace(Question,space(1),space(0))=Replace(@Question,space(1),space(0))
		and Replace(Answer,space(1),space(0))=Replace(@Answer,space(1),space(0))
		and MasterFAQId<>@MasterFAQId
	)
	Begin
	set @oldvalues=
		(
		SELECT top 1 * from [dbo].[MasterFAQs] where  MasterFAQId=@MasterFAQId
		FOR JSON PATH, INCLUDE_NULL_VALUES 
		)

	    Update [dbo].[MasterFAQs]
		Set
	
		Question=@Question,
		Answer=@Answer,
		LastModifiedBy = @userid,    
        LastModifiedOn = @current_date,    
        LastModifiedIpAddress = @IpAddress,    
        IsActive = @IsActive,    
        IsDeleted = 0  
		Where MasterFAQId=@MasterFAQId;

		set @newvalues=
		(
		SELECT top 1 * from [dbo].[MasterFAQs] where  MasterFAQId=@MasterFAQId
		FOR JSON PATH, INCLUDE_NULL_VALUES 
		)
     Begin Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename =@tablename,
			@Screen =@Screen,
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey =@uniquekey,
			@UserId =@UserId,
			@IpAddress=@IpAddress;
		End Try
 
		Begin Catch
		End Catch;



		SELECT cast(1 as bit) IsSuccess, 'FAQ updated successfully.' AS [Message], '' AS ErrorDetail,@MasterFAQId As Data;           
      
	End
	Else
	Begin
	  	 SELECT cast(0 as bit) IsSuccess, 'FAQ already exists' AS [Message], '' AS ErrorDetail,0 As Data;  
	End
End
Else if(@Action ='D')
Begin
 set @oldvalues=
		(
		SELECT top 1 * from [dbo].[MasterFAQs] where  MasterFAQId=@MasterFAQId
		FOR JSON PATH, INCLUDE_NULL_VALUES 
		)
  Update [dbo].[MasterFAQs]
		Set			
		DeletedBy = @userid,    
        DeletedOn = @current_date,    
        DeletedIpAddress = @IpAddress,    
        IsActive = 0,    
        IsDeleted = 1 
		Where MasterFAQId=@MasterFAQId;


	    Update [dbo].[MasterFAQs]
		Set	
		Question=@Question,
		Answer=@Answer,
		LastModifiedBy = @userid,    
        LastModifiedOn = @current_date,    
        LastModifiedIpAddress = @IpAddress,    
        IsActive = 0,    
        IsDeleted = 1  
		Where MasterFAQId=@MasterFAQId;

		set @newvalues=
		(
		SELECT top 1 * from [dbo].[MasterFAQs] where  MasterFAQId=@MasterFAQId
		FOR JSON PATH, INCLUDE_NULL_VALUES 
		)
      Begin Try
			Exec dbo.usp_adm_SaveAuditLogFromTable @tablename =@tablename,
			@Screen =@Screen,
			@oldvalues = @oldvalues,
			@newvalues =@newvalues ,
			@uniquekey =@uniquekey,
			@UserId =@UserId,
			@IpAddress=@IpAddress;
		End Try
 
		Begin Catch
		End Catch;

		SELECT cast(1 as bit) IsSuccess, 'FAQ deleted successfully.' AS [Message], '' AS ErrorDetail,@MasterFAQId As Data;           
      
End
End