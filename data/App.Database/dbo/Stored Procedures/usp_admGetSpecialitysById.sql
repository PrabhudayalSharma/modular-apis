CREATE PROCEDURE [dbo].[usp_admGetSpecialitysById] (@SpecialityID INT = 0)
AS
BEGIN
    SELECT t.[SpecialityID]
        , t.[SpecialityName]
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
    FROM [mst].[MasterSpecialitys] t
    WHERE t.[SpecialityID] = @SpecialityID
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END