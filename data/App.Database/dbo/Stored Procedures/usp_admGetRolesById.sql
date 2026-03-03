CREATE PROCEDURE [dbo].[usp_admGetRolesById] (@RoleId INT = 0)
AS
BEGIN
    SELECT t.[RoleId]
        , t.[RoleName]
        , t.[CodeKey]
        , t.[IsSystem]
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
    FROM [org].[Roles] t
    WHERE t.[RoleId] = @RoleId
        AND ISNULL(t.[IsActive], 1) = 1
        AND ISNULL(t.[IsDeleted], 0) = 0
END