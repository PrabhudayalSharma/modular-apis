CREATE    PROCEDURE GetScreeningToolInfoWithDateFilter -- 3,1,'','',1,100  
    @ClientID INT,    
    @TypeId INT,    
    @StartDate NVARCHAR(100) = NULL,    
    @EndDate NVARCHAR(100) = NULL,    
    @PageNumber INT = 1,    
    @PageSize INT = 10    
AS    
BEGIN    
    SET NOCOUNT ON;    
    
    DECLARE @Offset INT;    
    SET @Offset = (@PageNumber - 1) * @PageSize;    
    
    -- Convert date strings to DATE only when not NULL or empty  
    DECLARE @ConvertedStartDate DATE = NULL;  
    DECLARE @ConvertedEndDate DATE = NULL;  
  
    IF (@StartDate IS NOT NULL AND @StartDate <> '')   
        BEGIN   
            SET @ConvertedStartDate = CONVERT(DATE, @StartDate, 101); -- MM/DD/YYYY  
        END  
  
    IF (@EndDate IS NOT NULL AND @EndDate <> '')   
        BEGIN   
            SET @ConvertedEndDate = CONVERT(DATE, @EndDate, 101); -- MM/DD/YYYY  
        END  
  
    SELECT    
        ScreeningToolId,    
        TypeId,    
        ClientId,    
        Score,    
        Result,    
        IsComplete,  
        CreatedOn,
		Version,
		AssignedToId
    FROM    
        org.ScreeningToolInfo   
    WHERE    
        IsComplete = 1    
        AND IsDeleted = 0    
        AND IsActive = 1    
        AND ClientId = @ClientID    
        AND TypeId = @TypeId    
        AND (@ConvertedStartDate IS NULL OR CreatedOn >= @ConvertedStartDate)    
        AND (@ConvertedEndDate IS NULL OR CreatedOn <= @ConvertedEndDate)    
    ORDER BY    
        CreatedOn DESC    
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;    
END;