CREATE PROCEDURE [dbo].[usp_mstGetICDCodeById] (@ICDCodeId INT = 0)
AS
BEGIN
    SELECT t.[ICDCodeId]
        , t.[ICDCode]
        , t.[ICDCodeDesc]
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
    FROM [mst].[MasterICDCode] t
    WHERE t.[ICDCodeId] = @ICDCodeId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END