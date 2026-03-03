CREATE   PROCEDURE [dbo].[usp_admSaveAppointmentType]
(
	@AppointmentTypeId INT = 0
	, @AppointmentTypeName NVARCHAR(MAX) = ''
	, @UserId INT = 0
	, @IpAddress NVARCHAR(500) = ''
	, @Action NVARCHAR(5) = 'A'
)
AS
BEGIN
	-- Validating actions
	IF @Action NOT IN('A', 'U', 'D')
		BEGIN
			SELECT	CAST(0 AS BIT) [IsSuccess]
					, 'Invalid operation requested.' [Message]
					, 500 [StatusCode]
					, -1 [Data]
			RETURN;
		END

	-- In add mode ignoring primary key value
	SELECT @AppointmentTypeId = CASE WHEN @Action = 'A' THEN 0 ELSE ISNULL(@AppointmentTypeId, 0) END;
	SELECT @AppointmentTypeName = LTRIM(RTRIM(ISNULL(@AppointmentTypeName, '')));

	-- In Add/Update mode validating inputs
	IF @Action IN('A', 'U') AND @AppointmentTypeName = ''
		BEGIN
			SELECT	CAST(0 AS BIT) [IsSuccess]
					, 'Appointment type should not be empty.' [Message]
					, 500 [StatusCode]
					, -1 [Data]
			RETURN;
		END

	-- In Add/Update mode validating duplicacy
	IF @Action IN('A', 'U')
		AND EXISTS (
			SELECT	TOP 1 1
			FROM	[mst].[MasterAppointmentType] t
			WHERE	t.[AppointmentTypeName] = @AppointmentTypeName
					AND t.[AppointmentTypeId] <> @AppointmentTypeId
					AND t.[IsActive] = 1
					AND t.[IsDeleted] = 0
		)
		BEGIN
			SELECT	CAST(0 AS BIT) [IsSuccess]
					, 'Appointment type already exists.' [Message]
					, 500 [StatusCode]
					, -1 [Data]
			RETURN;
		END

	-- In Update/Delete mode checking existance of records
	IF @Action IN('U', 'D')
		AND NOT EXISTS (
			SELECT	TOP 1 1
			FROM	[mst].[MasterAppointmentType] t
			WHERE	t.[AppointmentTypeId] = @AppointmentTypeId
					AND t.[IsActive] = 1
					AND t.[IsDeleted] = 0
		)
		BEGIN
			SELECT	CAST(0 AS BIT) [IsSuccess]
					, 'Appointment type does not exists.' [Message]
					, 500 [StatusCode]
					, -1 [Data]
			RETURN;
		END

	IF @Action = 'A'
		BEGIN
			INSERT INTO [mst].[MasterAppointmentType]
			(
				[AppointmentTypeName]
				, [CreatedBy]
				, [CreatedOn]
				, [CreatedIpAddress]
				, [IsActive]
				, [IsDeleted]		
			)
			SELECT	@AppointmentTypeName [AppointmentTypeName]
					, @UserId [CreatedBy]
					, GETUTCDATE() [CreatedOn]
					, @IpAddress [CreatedIpAddress]
					, 1 [IsActive]
					, 0 [IsDeleted];
	
			SELECT @AppointmentTypeId = SCOPE_IDENTITY();

			SELECT	CAST(1 AS BIT) [IsSuccess]
					, 'Appointment type saved successfully.' [Message]
					, 200 [StatusCode]
					, @AppointmentTypeId [Data];
		END

	IF @Action = 'U'
		BEGIN
			UPDATE	t
			SET		t.[AppointmentTypeName] = @AppointmentTypeName
					, t.[LastModifiedBy] = @UserId
					, t.[LastModifiedOn] = GETUTCDATE()
					, t.[LastModifiedIpAddress] = @IpAddress
			FROM	[mst].[MasterAppointmentType] t
			WHERE	t.[IsActive] = 1
					AND t.[IsDeleted] = 0
					AND t.[AppointmentTypeId] = @AppointmentTypeId;

			SELECT	CAST(1 AS BIT) [IsSuccess]
					, 'Appointment type updated successfully.' [Message]
					, 200 [StatusCode]
					, @AppointmentTypeId [Data];
		END

	IF @Action = 'D'
		BEGIN
			UPDATE	t
			SET		t.[IsActive] = 0
					, t.[IsDeleted] = 1
					, t.[DeletedBy] = @UserId
					, t.[DeletedOn] = GETUTCDATE()
					, t.[DeletedIpAddress] = @IpAddress
			FROM	[mst].[MasterAppointmentType] t
			WHERE	t.[IsActive] = 1
					AND t.[IsDeleted] = 0
					AND t.[AppointmentTypeId] = @AppointmentTypeId;

			SELECT	CAST(1 AS BIT) [IsSuccess]
					, 'Appointment type deleted successfully.' [Message]
					, 200 [StatusCode]
					, @AppointmentTypeId [Data];
		END
END