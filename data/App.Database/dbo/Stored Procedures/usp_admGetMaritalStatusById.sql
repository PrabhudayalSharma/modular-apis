CREATE PROCEDURE [dbo].[usp_admGetMaritalStatusById] (@MaritalStatusId INT = 0)
AS
BEGIN
    SELECT t.[MaritalStatusId]
        , t.[MaritalStatusName]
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
    FROM [mst].[MasterMaritalStatus] t
    WHERE t.[MaritalStatusId] = @MaritalStatusId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END