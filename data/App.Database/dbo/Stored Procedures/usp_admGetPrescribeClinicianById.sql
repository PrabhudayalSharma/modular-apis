CREATE PROCEDURE [dbo].[usp_admGetPrescribeClinicianById] (@PrescribeClinicionID INT = 0)
AS
BEGIN
    SELECT t.[PrescribeClinicionID]
        , t.[PrescribeClinicionName]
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
    FROM [mst].[MasterPrescribeClinician] t
    WHERE t.[PrescribeClinicionID] = @PrescribeClinicionID
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END