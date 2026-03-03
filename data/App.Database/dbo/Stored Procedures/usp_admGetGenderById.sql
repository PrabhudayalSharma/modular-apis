CREATE PROCEDURE [dbo].[usp_admGetGenderById] (@GenderId INT = 0)
AS
BEGIN
    SELECT t.[GenderId]
        , t.[GenderName]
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
    FROM [mst].[MasterGender] t
    WHERE t.[GenderId] = @GenderId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END