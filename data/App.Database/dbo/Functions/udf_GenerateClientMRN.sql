
CREATE   FUNCTION [dbo].[udf_GenerateClientMRN] 
(
    @OrganizationId INT,
    @ClientId INT,
    @FirstName NVARCHAR(MAX),
    @LastName NVARCHAR(MAX)
)
RETURNS NVARCHAR(MAX)
AS
BEGIN
    
    DECLARE @ClientCode NVARCHAR(MAX);
    
    -- Generating the client code
    SET @ClientCode = 'O' + CAST(@OrganizationId AS VARCHAR(MAX)) + '-' 
                      + UPPER(RIGHT(YEAR(GETUTCDATE()), 2)) 
                      + UPPER(LEFT(@FirstName, 1)) 
                      + LEFT(@LastName, 1) + '-' 
                      + CAST(@ClientId AS VARCHAR(MAX));
    
    -- Returning the generated client code
    RETURN @ClientCode;
END;