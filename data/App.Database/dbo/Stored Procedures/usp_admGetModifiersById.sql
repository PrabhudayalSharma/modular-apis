CREATE PROCEDURE [dbo].[usp_admGetModifiersById] (@ModifierId INT = 0)
AS
BEGIN
    SELECT t.[ModifierId]
        , t.[ModifierName]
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
    FROM [mst].[MasterModifiers] t
    WHERE t.[ModifierId] = @ModifierId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END