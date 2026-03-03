CREATE PROCEDURE [dbo].[usp_admGetCardTypeById] (@CardTypeId INT = 0)
AS
BEGIN
    SELECT t.[CardTypeId]
        , t.[CardTypeName]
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
    FROM [mst].[MasterCardType] t
    WHERE t.[CardTypeId] = @CardTypeId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END