using App.Common.Models;
using App.Core.Interfaces.SuperAdmin;
using App.Core.Models.SuperAdmin.Organizations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.SuperAdmin
{
    [Route("api/[controller]")]
    [ApiController]
    //[AllowAnonymous]
    public class OrganizationsController : ControllerBase
    {
        private readonly ILogger<OrganizationsController> _logger;
        private readonly IOrganizationsService _organizationsService;

        public OrganizationsController(ILogger<OrganizationsController> logger, IOrganizationsService organizationsService)
        {
            _logger = logger;
            _organizationsService = organizationsService;
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDeleteOrganization([FromBody] OrganizationsDto organizationsDto)
        {
            var result = await _organizationsService.AddUpdateDeleteOrganization(organizationsDto);

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> GetAllOrganizationDetails([FromBody] PageFilterDto filter)
        {
            var result = await _organizationsService.GetAllOrganizationDetails(filter);

            return Ok(result);
        }
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetOrganizationDetailsById(int id)
        {
            var result = await _organizationsService.GetOrganizationDetailsById(id);

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> SetActiveInactiveLocation([FromBody] SetActiveInactiveOrganization request)
        {
            var result = await _organizationsService.SetActiveInactiveOrganization(request);
            return Ok(result);
        }
    }
}
