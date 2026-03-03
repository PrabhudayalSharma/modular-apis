CREATE PROCEDURE [dbo].[usp_admGetCountriesById] (@CountryID INT = 0)
AS
BEGIN
    SELECT t.[CountryID]
        , t.[CountryName]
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
    FROM [mst].[MasterCountries] t
    WHERE t.[CountryID] = @CountryID
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END