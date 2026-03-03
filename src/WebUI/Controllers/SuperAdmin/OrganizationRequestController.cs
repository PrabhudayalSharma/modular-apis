using App.Common.Models;
using App.Core.Interfaces.SuperAdmin;
using App.Core.Models.SuperAdmin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.SuperAdmin
{
    [Route("api/[controller]")]
    [ApiController]

    public class OrganizationRequestController : ControllerBase
    {
        private readonly ILogger<OrganizationRequestController> _logger;
        private readonly IOrganizationRequestService _organizationRequest;
        private readonly IMasterAddressService _addressService;

        public OrganizationRequestController(ILogger<OrganizationRequestController> logger, IOrganizationRequestService organizationRequest, IMasterAddressService addressService)
        {
            _logger = logger;
            _organizationRequest = organizationRequest;
            _addressService = addressService;
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> AddOrganizationRequest([FromBody] OrganizationRequestDto organizationRequestDto)
        {
            var result = await _organizationRequest.SaveOrganizationRequest(organizationRequestDto);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetOrganizationRequestList([FromBody] PageFilterDto filter)
        {
            var result = await _organizationRequest.GetRequestList(filter);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> SetActiveInactiveOrganizationRequest(OrganizationRequestActiveDto requestActiveDto)
        {
            var result = await _organizationRequest.SetActiveInActive(requestActiveDto);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetOrganizationRequestById(int id)
        {
            var result = await _organizationRequest.GetRequestDetailById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteOrganizationRequest(int id)
        {
            var result = await _organizationRequest.DeleteRequest(id);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> SaveCountry([FromBody] MasterAddressDto filter)
        {
            var result = await _addressService.AddUpdateCountry(filter);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> SaveState([FromBody] MasterAddressDto filter)
        {
            var result = await _addressService.AddUpdateState(filter);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> SaveCity([FromBody] MasterAddressDto filter)
        {
            var result = await _addressService.AddUpdateCity(filter);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> GetCountryList([FromBody] SearchFilterDto filter)
        {
            var result = await _addressService.GetAllCountryList(filter);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> GetCityList([FromBody] SearchFilterDto filter)
        {
            var result = await _addressService.GetAllCityList(filter);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> GetStateList([FromBody] SearchFilterDto filter)
        {
            var result = await _addressService.GetAllStateList(filter);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("[action]")]
        public async Task<IActionResult> EmailVerfication([FromBody] EmailVerificarionDTO emailVerificarion)
        {
            var result = _addressService.EmailVerfication(emailVerificarion);

            return Ok(result);
        }
    }
}
