CREATE PROCEDURE [dbo].[usp_clmUpdateClaimStatus]
    @ClaimId INT,
    @Status NVARCHAR(50)
AS
BEGIN
    UPDATE [clm].[Claims]
    SET [ClaimStatus] = 2
	 WHERE [ClaimId] =@ClaimId
    --WHERE [ClaimId] IN( select ClaimId from [clm].[SubmittedClaims] where SubmittedClaimId=@ClaimId);

	UPDATE [pat].[ClientAppointments] SET isPrimeToBill=1  WHERE AppointmentId =(SELECT ClaimId FROM clm.Claims WHERE [ClaimId] =@ClaimId) 
END;