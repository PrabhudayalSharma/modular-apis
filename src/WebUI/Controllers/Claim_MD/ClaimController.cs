using App.Common.Models;
using App.Core.Interfaces.Claims;
using App.Core.Models.Claims;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;

namespace WebUI.Controllers.Claim_MD
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClaimController : ControllerBase
    {
        private readonly IClaimMDService _claimMDService;

        public ClaimController(IClaimMDService claimMDService)
        {
            _claimMDService = claimMDService;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> GetClaims([FromBody] GetClaimsDto request)
        {
            var result = await _claimMDService.GetClaims(request);
            return Ok(result);
        }

        [HttpGet("[action]/{AppointmentId}")]
        public async Task<IActionResult> CreateClaimByAppointmentId(int AppointmentId)
        {
            var response = await _claimMDService.CreateClaim(AppointmentId);
            return Ok(response);
        }

        [HttpPost]
        [Route("UploadBatchFiles")]
        public async Task<IActionResult> UploadBatchFiles(ClaimUploadModel claimModel)
        {
            var response = await _claimMDService.UploadBatchFile(claimModel);
            return Ok(response);
        }

        [HttpGet("[action]/{ClientId}")]
        public async Task<IActionResult> EligibilityCheck(int ClientId)
        {
            var response = await _claimMDService.EligibilityCheck(ClientId);
            return Ok(response);
        }

        [HttpPost]
        [Route("EraResponseList")]
        public async Task<IActionResult> EraResponseList()
        {
            var response = await _claimMDService.ERAResponseList();
            return Ok(response);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> GetEraResponseBylastEraId(PageFilterDto model)
        {
            var response = await _claimMDService.GetClaimERAResponse(model);
            return Ok(response);
        }

        [HttpGet]
        [Route("GetClaimResponseFromClaimMd")]
        public async Task<IActionResult> GetClaimResponseFromClaimMD()
        {
            var response = await _claimMDService.ClaimMDResponse();
            return Ok(response);
        }

        [HttpPost]
        [Route("UploadSecondarySubmissionBatchFile")]
        public async Task<IActionResult> UploadSecondarySubmissionBatchFile(ClaimSeconderyUploadModel claimSecModel)
        {
            var response = await _claimMDService.UploadSecondarySubmissionBatchFile(claimSecModel);
            return Ok(response);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> UploadMultipleBatchFiles(MultipleClaimsUploadModel claimsModel)
        {
            var result = await _claimMDService.UploadMultipleBatchFile(claimsModel);
            return Ok(result);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> UploadTertiarySubmissionBatchFile(ClaimTertiaryUploadModel claimModel)
        {
            var result = await _claimMDService.UploadTertiarySubmissionBatchFile(claimModel);
            return Ok(result);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> GetSubmittedClaims([FromBody] GetClaimsDto request)
        {
            var result = await _claimMDService.GetSubmittedClaims(request);
            return Ok(result);
        }

        [HttpGet("[action]/{claimMDId}")]
        public async Task<IActionResult> GetClaimResponseMessage(int claimMDId)
        {
            var result = await _claimMDService.GetClaimResponseMessage(claimMDId);
            return Ok(result);
        }

        [HttpPost("[action]/{ClaimId}")]
        public async Task<IActionResult> DeleteClaim(int ClaimId)
        {
            var result = await _claimMDService.DeleteClaim(ClaimId);
            return Ok(result);
        }

        [HttpGet("[action]/{ClaimId}")]
        public async Task<IActionResult> GetAllClaimServiceLines(int ClaimId)
        {
            var result = await _claimMDService.GetAllClaimServiceLines(ClaimId);
            return Ok(result);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> UpdateClaimDetails([FromBody] UpdateClaimDetailsDto request)
        {
            var result = await _claimMDService.UpdateClaimDetails(request);
            return Ok(result);
        }

        [HttpGet("[action]/{eraid}")]
        public async Task<IActionResult> GetEraDetailPdf(int eraid)
        {
            var response = await _claimMDService.GetEraDetailPdf(eraid);
            return Ok(response);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> DownloadClaimById(ClaimUploadModel request)
        {
            var result = await _claimMDService.DownloadXmlFile(request);
            return Ok(result);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> DownloadMultipleClaimByIds(MultipleClaimsUploadModel request)
        {
            var result = await _claimMDService.DownloadMultipleXmlFile(request);
            return Ok(result);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetAdjustmentCode()
        {
            var result = await _claimMDService.GetAdjustmentCodeList();
            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> PaperClaim([FromBody] PaperClaimRequestDto model)
        {
            var pdfStream = await _claimMDService.GeneratePaperClaim(model);

            byte[] file = pdfStream.ToArray();

            MemoryStream ms = new MemoryStream();
            ms.Write(file, 0, file.Length);
            ms.Position = 0;

            return File(fileStream: ms, contentType: "application/pdf", fileDownloadName: "PaperClaimFile.pdf");
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> DeleteClaims([FromBody] MultipleClaimsUploadModel model)
        {
            var result = await _claimMDService.DeleteClaims(model);
            return Ok(result);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> GetClaimsForledgerDetail([FromBody] GetClaimsForLedgerRequest model)
        {
            var result = await _claimMDService.GetClaimsForledgerDetail(model);
            return Ok(result);
        }
    }
}
