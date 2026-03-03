CREATE   PROCEDURE [dbo].[log_SaveErrorLog]
	@status_code int
	, @error_description nvarchar(max)
	, @inner_exception nvarchar(max)
	, @source nvarchar(max)
	, @stack_trace nvarchar(max)
	, @user_id int
AS
BEGIN
	INSERT	[dbo].[ErrorLogs]
	(
		[status_code]
		, [error_description]
		, [inner_exception]
		, [source]
		, [stack_trace]
		, [error_time]
		, [active]
		, [created_datetime]
		, [created_by]
	)
	SELECT	@status_code [status_code]
			, @error_description [error_description]
			, @inner_exception [inner_exception]
			, @source [source]
			, @stack_trace [stack_trace]
			, GETUTCDATE() [error_time]
			, 1 [active]
			, GETUTCDATE() [created_datetime]
			, @user_id [created_by];
END