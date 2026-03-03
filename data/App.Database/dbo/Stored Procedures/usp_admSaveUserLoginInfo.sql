/*
Author        : Girish S.
Created Date  :
Modified Date :
Purpose       : to save Login Info 
Description   : 
*/
CREATE   procedure [dbo].[usp_admSaveUserLoginInfo]
@RoleId int,
@MemberId int,
@FirstName	varchar(50),
@LastName	varchar(50),
@MobileNo nvarchar(40),
@OrganizationId int,
@Email  nvarchar(1000),
@Password nvarchar(200),
@UserTimeZone nvarchar(6),
@UserId int =0,
@loginUserId int
as
Begin
Set NoCount On

--BEGIN TRY
--BEGIN TRANSACTION;
--BEGIN
DECLARE @Guid uniqueidentifier ,
@CurrentDate datetime2 =getutcdate()
if (@UserId=0)
begin

	if not exists(select top 1 Email from org.[User] where OrganizationId= @OrganizationId  and Email=@Email
	and IsActive=1 and IsDeleted=0
	)
	begin
	    Set @Guid = NEWID();
	    insert into org.[User](FirstName,LastName,Email,Password,MobileNo,RoleId,UserTimeZone,
		OrganizationId,	IsActive,IsDeleted,CreatedBy,CreatedOn,Guid)
		select   @FirstName,@LastName,@Email,[dbo].[udf_EncryptText](@Guid,@Password),@MobileNo, @RoleId,@UserTimeZone,
		@OrganizationId,1,0,@loginUserId,@CurrentDate,@Guid;

		 select @Userid=Userid from org.[User] where OrganizationId= @OrganizationId  and Email=@Email;

		if (@RoleId=2 or @RoleId=3)
		begin  
		    Update  org.OrgMemberInfo
			Set Userid=@Userid
			where  OrgMemberId=@MemberId;
		end
		else
		begin 
		    Update  pat.ClientInfo
			Set Userid=@Userid
			where  ClientId=@MemberId;

		end		
		 SELECT cast(1 as bit) IsSuccess, 'User Login Details saved successfully.' AS [Message], '' AS ErrorDetail,@Userid As Data;

	end
	else
	begin
	   -- Select 403 as Status , 'User Login Details already exists.' as  [Message],  '' as ErrorDetail , cast(0 as bit) IsSuccess
		 SELECT cast(0 as bit) IsSuccess, 'User Login Details already exists.' AS [Message], '' AS ErrorDetail,@Userid As Data;
	end
end
else
Begin

    if  exists(select * from org.[User] where OrganizationId= @OrganizationId  and Email=@Email
	and [dbo].[udf_DecryptText](Guid,Password)=@Password and  IsActive=1 and IsDeleted=0
	and (UserId<>@UserId or UserId=@UserId)
	)
	begin
	
	  SELECT cast(0 as bit) IsSuccess, 'User Login Details already exists.' AS [Message], '' AS ErrorDetail,0 As Data;
	   --ROLLBACK TRANSACTION
	   return
	end
	else
	begin	
	  
	   update org.[User]
	   set 
	     Email=@Email,
		 Password=[dbo].[udf_EncryptText](Guid,@Password),
		 LastModifiedBy=@loginUserId,
         LastModifiedOn=@CurrentDate		
	   where  UserId=@UserId;

	   if (@RoleId=2 or @RoleId=3)
		begin  
		    Update  org.OrgMemberInfo
			Set Userid=@Userid
			where  OrgMemberId=@MemberId;
		end
		else
		begin 
		    Update  org.OrgClientInfo
			Set Userid=@Userid
			where  ClientId=@MemberId;

		end
		
		  SELECT cast(1 as bit) IsSuccess, 'User Login Details saved successfully.' AS [Message], '' AS ErrorDetail,@Userid As Data;
	

	end
End

--COMMIT TRANSACTION
--END
--END TRY
--BEGIN CATCH
--	IF @@TRANCOUNT > 0
--			ROLLBACK TRANSACTION

--		--set @success=0
--	  SELECT 500 AS STATUS
--			, 'Something went wrong. Request cannot be processed.' AS [Message]
--			, ERROR_MESSAGE() AS ErrorDetail, cast(0 as bit) IsSuccess;

--	 insert into dbo.ErrorLogs(status_code,error_description,inner_exception,error_time,
--	 source,created_datetime,created_by)
--	 select ERROR_NUMBER(),ERROR_MESSAGE() ,'Error Line'+ cast(ERROR_LINE() as varchar(100)), @CurrentDate,
--	 ERROR_PROCEDURE(),@CurrentDate,@loginUserId;
			
			
--END CATCH
End