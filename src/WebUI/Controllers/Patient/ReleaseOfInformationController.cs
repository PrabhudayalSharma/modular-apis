using App.Common.Models;
using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.ReleaseOfInformation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Patient
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReleaseOfInformationController : ControllerBase
    {
        private readonly ILogger<ReleaseOfInformationController> _logger;
        private readonly IReleaseOfInformationService _roiService;

        public ReleaseOfInformationController(ILogger<ReleaseOfInformationController> logger, IReleaseOfInformationService roiService)
        {
            _logger = logger;
            _roiService = roiService;
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateReleaseOfInformation([FromBody] ReleaseOfInformationDto releaseOfInformationDto)
        {
            var result = await _roiService.AddUpdateReleaseOfInformation(releaseOfInformationDto);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AssignReleaseOfInformation([FromBody] AssignReleaseOfInformationDto assignReleaseOfInformationDto)
        {
            var result = await _roiService.AssignReleaseOfInformation(assignReleaseOfInformationDto);
            return Ok(result);
        }
        [HttpPost("[action]/{ClientId}")]
        public async Task<IActionResult> GetReleaseOfInformationByClientId(PageFilterDto filter, int ClientId)
        {
            var result = await _roiService.GetReleaseOfInformationByClientId(filter, ClientId);
            return Ok(result);
        }
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetReleaseOfInformationById(int id)
        {
            var result = await _roiService.GetReleaseOfInformationById(id);
            return Ok(result);
        }
        [HttpGet("[action]/{OrganizationId}")]
        public async Task<IActionResult> GetOrganizationEmailNumber(int OrganizationId)
        {
            var result = await _roiService.GetOrganizationEmailNumber(OrganizationId);
            return Ok(result);
        }

    }
}
