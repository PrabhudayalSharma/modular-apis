using App.Common.Models;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.FaciltitesSetUp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency
{
    [Route("api/[controller]")]
    [ApiController]
    //[AllowAnonymous]
    public class OrgFacilitiesSetupController : ControllerBase
    {
        private readonly ILogger<OrgFacilitiesSetupController> _logger;
        private readonly IOrgFacilitiesSetupService _orgFacilitiesSetupService;

        public OrgFacilitiesSetupController(ILogger<OrgFacilitiesSetupController> logger, IOrgFacilitiesSetupService orgFacilitiesSetupService)
        {
            _logger = logger;
            _orgFacilitiesSetupService = orgFacilitiesSetupService;
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDeleteOrgFacilitiesSetup([FromBody] OrgFacilitiesSetupDto orgFacilitiesSetupDto)
        {
            var result = await _orgFacilitiesSetupService.AddUpdateDeleteOrgFacilitiesSetup(orgFacilitiesSetupDto);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> GetAllOrgFacilitiesSetupList([FromBody] PageFilterDto filter, int OrgId)
        {
            var result = await _orgFacilitiesSetupService.GetAllOrgFacilitiesSetupList(filter, OrgId);
            return Ok(result);
        }
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetOrgFacilitiesSetupById(int id)
        {
            var result = await _orgFacilitiesSetupService.GetOrgFacilitiesSetupById(id);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDeleteOrgFacilitiesSetupLocations([FromBody] OrgFacilitySetupLocationDto locationDto)
        {
            var result = await _orgFacilitiesSetupService.AddUpdateDeleteOrgFacilitiesSetupLocations(locationDto);
            return Ok(result);
        }
        [HttpPost("[action]/{OrgId}")]
        public async Task<IActionResult> GetAllOrgFacilitiesSetupLocationsList([FromBody] PageFilterDto filter, int OrgId)
        {
            var result = await _orgFacilitiesSetupService.GetAllOrgFacilitiesSetupLocationsList(filter, OrgId);
            return Ok(result);
        }
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetOrgFacilitiesSetupLocationById(int id)
        {
            var result = await _orgFacilitiesSetupService.GetOrgFacilitiesSetupLocationById(id);
            return Ok(result);
        }
        [HttpGet("[action]/{OrgId}")]
        public async Task<IActionResult> GetOrgFacilitiesAddressList(int OrgId)
        {
            var result = await _orgFacilitiesSetupService.GetOrgFacilitiesAddressList(OrgId);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> SetActiveInactiveLocation([FromBody] SetActiveInactiveLocation request)
        {
            var result = await _orgFacilitiesSetupService.SetActiveInactiveLocation(request);
            return Ok(result);
        }

        /*[HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateOrgFacilitiesSetupPayToAddress([FromBody] OrgFacilitySetupPayToAddressDto addressDto)
        {
            var result = await _orgFacilitiesSetupService.AddUpdateOrgFacilitiesSetupPayToAddress(addressDto);
            return Ok(result);
        }
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetOrgFacilitiesSetupPayToAddressById(int id)
        {
            var result = await _orgFacilitiesSetupService.GetOrgFacilitiesSetupPayToAddressById(id);
            return Ok(result);
        }*/
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllOrgLocationsList()
        {
            var result = await _orgFacilitiesSetupService.GetAllOrgLocationsList();
            return Ok(result);
        }
    }
}
