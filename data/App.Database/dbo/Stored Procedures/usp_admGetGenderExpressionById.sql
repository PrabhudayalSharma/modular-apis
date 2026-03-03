CREATE PROCEDURE [dbo].[usp_admGetGenderExpressionById] (@GenderExpressionId INT = 0)
AS
BEGIN
    SELECT t.[GenderExpressionId]
        , t.[GenderExpressionName]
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
    FROM [mst].[MasterGenderExpression] t
    WHERE t.[GenderExpressionId] = @GenderExpressionId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END