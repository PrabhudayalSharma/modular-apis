CREATE PROCEDURE [dbo].[usp_admGetLabsTestTypeById] (@TestTypeId INT = 0)
AS
BEGIN
    SELECT t.[TestTypeId]
        , t.[TestTypeName]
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
    FROM [prog].[MasterLabsTestType] t
    WHERE t.[TestTypeId] = @TestTypeId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END