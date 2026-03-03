CREATE   PROCEDURE [dbo].[usp_admGetAppointmentTypeById]
(
	@AppointmentTypeId INT = 0
)
AS
BEGIN
	SELECT	t.[AppointmentTypeId]
			, t.[AppointmentTypeName]
			, t.[CreatedBy]
			, t.[CreatedOn]
			, t.[CreatedIpAddress]
			, t.[LastModifiedBy]
			, t.[LastModifiedOn]
			, t.[LastModifiedIpAddress]
			, t.[IsActive]
			, t.[IsDeleted]
			, t.[DeletedBy]
			, t.[DeletedOn]
			, t.[DeletedIpAddress]
			, t.[OrganizationId]
	FROM	[mst].[MasterAppointmentType] t
	WHERE	t.[AppointmentTypeId] = @AppointmentTypeId
			AND ISNULL(t.[IsActive], 1) = 1
			AND ISNULL(t.[IsDeleted], 0) = 0
END