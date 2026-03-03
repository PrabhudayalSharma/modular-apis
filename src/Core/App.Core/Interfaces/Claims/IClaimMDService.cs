using App.Common.Models;
using App.Core.Models.Claims;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Claims
{
    public interface IClaimMDService
    {
        public Task<AppResponse<string>> CreateClaim(int AppointmentId);
        public Task<AppResponse<EligibilityCheckDto>> EligibilityCheck(int ClientId);
        public Task<AppResponse<App.Core.Models.Claims.Claim>> UploadBatchFile(ClaimUploadModel claims);
        public Task<AppResponse<ERAResponseModel>> ERAResponseList();
        public Task<PagedResultDto<ERAResponseData>> GetClaimERAResponse(PageFilterDto pageFilter);
        public Task<AppResponse<object>> ClaimMDResponse();
        public Task<AppResponse<App.Core.Models.Claims.Claim>> UploadSecondarySubmissionBatchFile(ClaimSeconderyUploadModel claimSecModel);
        public Task<AppResponse<App.Core.Models.Claims.Claim>> UploadTertiarySubmissionBatchFile(ClaimTertiaryUploadModel claimModelVM);
        public Task<AppResponse<App.Core.Models.Claims.Claim>> UploadMultipleBatchFile(MultipleClaimsUploadModel claims);
        public Task<AppResponse<GetAdjustmentCodeVm>> GetAdjustmentCodeList();
        public Task<AppResponse<List<Payer>>> PayerList();
        public Task<AppResponse<GetAcknowledgedClaimVM>> GetAcknowledgedClaims(GetAcknowledgedClaimsDto req);
        public Task<AppResponse<ERADetailPdfModel>> GetEraDetailPdf(int eraid);
        public Task<PagedResultDto<ClaimResponseVm>> GetClaims(GetClaimsDto getClaimsDto);
        public Task<PagedResultDto<ClaimResponseVm>> GetSubmittedClaims(GetClaimsDto getClaimsDto);
        public Task<AppResponse<ClaimResponsesAndMessagesDto>> GetClaimResponseMessage(int claimMDId);
        public Task<AppResponse<GetClaimDataVm>> GetAllClaimServiceLines(int req);
        public Task<AppResponse<string>> UpdateClaimDetails(UpdateClaimDetailsDto claimDetails);
        public Task<AppResponse<string>> DeleteClaim(int claimId);
        public Task<AppResponse<string>> DownloadXmlFile(ClaimUploadModel claimId);
        public Task<AppResponse<string>> DownloadMultipleXmlFile(MultipleClaimsUploadModel claimId);
        public Task<MemoryStream> GeneratePaperClaim(PaperClaimRequestDto model);
        public Task<AppResponse> DeleteClaims(MultipleClaimsUploadModel model);
        public Task<PagedResultDto<GetClaimsForLedgerDto>> GetClaimsForledgerDetail(GetClaimsForLedgerRequest request);
    }
}
