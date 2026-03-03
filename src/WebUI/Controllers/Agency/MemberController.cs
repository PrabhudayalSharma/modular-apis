using App.Core.Interfaces.Agency;
using App.Core.Models.Agency;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;


namespace WebUI.Controllers.Agency
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly ILogger<MemberController> _logger;
        private readonly IMemberService _memberService;
        private readonly IMembersDocumentService _memberDocumentService;
        public MemberController(ILogger<MemberController> logger, IMemberService memberService, IMembersDocumentService memberDocumentService)
        {
            _logger = logger;
            _memberService = memberService;
            _memberDocumentService = memberDocumentService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateMember([FromBody] MemberDto filter)
        {
            var result = await _memberService.AddUpdateMember(filter);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetAllMemberList([FromBody] MemberListRequestDto request)
        {
            var result = await _memberService.GetAllMemberDetails(request);
            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetOrgMemberList(OrgMemberListRequestDto request)
        {
            var result = await _memberService.GetOrgMemberList(request);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> DeleteMember(MemberRequestDto request)
        {
            var result = await _memberService.DeleteMember(request);
            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> HasPortalAccess([FromBody] HasPortalAccessDto request)
        {
            var result = await _memberService.HasPortalAccess(request);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> HasAgencyAccess([FromBody] HasAgencyAccessDto request)
        {
            var result = await _memberService.HasAgencyAccess(request);
            return Ok(result);
        }


        [HttpPost("[action]")]
        public async Task<IActionResult> SetActiveInactiveMember([FromBody] SetActiveIactiveAgencyDto request)
        {
            var result = await _memberService.SetActiveIactive(request);
            return Ok(result);
        }

        [HttpGet("[action]/{ProviderId}")]
        public async Task<IActionResult> GetProviderSigniture(int ProviderId)
        {
            var result = await _memberService.GetProviderSigneture(ProviderId);
            return Ok(result);
        }


        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetmemberbyId(int id)
        {
            var result = await _memberService.GetMemberDetailsById(id);
            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateMemberDocument([FromBody] MembersDocumentsDto membersDocumentsDto)
        {
            var result = await _memberDocumentService.AddUpdateMemberDocuments(membersDocumentsDto);
            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetAllMemberDocumentById(int id)
        {
            var result = await _memberDocumentService.GetMemberDocumentsById(id);
            return Ok(result);
        }

        [HttpGet("[action]/{imageurl}/{userId}")]
        public async Task<IActionResult> GetImageData(string imageurl, int userId)
        {
            var result = await _memberService.GetImageData(imageurl, userId);
            return Ok(new { path = result });
        }
    }
}
