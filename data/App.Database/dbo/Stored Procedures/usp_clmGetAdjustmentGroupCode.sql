-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
Create PROCEDURE [dbo].[usp_clmGetAdjustmentGroupCode]

AS
BEGIN
    SET NOCOUNT ON;

    -- Declare a variable to store the total count
  select MasterAdjustmentGroupCodeId,GroupCode,CodeDescription from [mst].[MasterAdjustmentGroupCode] where MasterAdjustmentGroupCodeId  in (18,19,20)
select MasterAdjustmentGroupCodeId,ReasonCode,CodeDescription from [mst].[MasterAdjustmentGroupCode] where MasterAdjustmentGroupCodeId  in (24,25,26)

	
    END
    
    --OFFSET (@PageNumber) * @PageSize ROWS
    --FETCH NEXT @PageSize ROWS ONLY;
	--SELECT @TotalCount AS TotalCount;