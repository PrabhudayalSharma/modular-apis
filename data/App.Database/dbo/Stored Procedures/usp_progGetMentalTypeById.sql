CREATE PROCEDURE [dbo].[usp_progGetMentalTypeById] (@MentalTypeId INT = 0)
AS
BEGIN
    SELECT t.[MentalTypeId]
        , t.[ExaminationTypeId]
        , t.[Name]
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
    FROM [prog].[MentalType] t
    WHERE t.[MentalTypeId] = @MentalTypeId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END