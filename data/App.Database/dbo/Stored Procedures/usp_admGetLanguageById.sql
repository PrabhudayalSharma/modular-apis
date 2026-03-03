CREATE PROCEDURE [dbo].[usp_admGetLanguageById] (@LanguageId INT = 0)
AS
BEGIN
    SELECT t.[LanguageId]
        , t.[LanguageName]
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
    FROM [mst].[MasterLanguage] t
    WHERE t.[LanguageId] = @LanguageId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END