CREATE PROCEDURE [dbo].[usp_admGetTerminationReasonById] (@TerminationReasonId INT = 0)
AS
BEGIN
    SELECT t.[TerminationReasonId]
        , t.[TerminationReasonName]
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
    FROM [prog].[MasterTerminationReason] t
    WHERE t.[TerminationReasonId] = @TerminationReasonId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END