using App.Common.Models;
using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.Payers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class PayersController : ControllerBase
    {
        private readonly ILogger<PayersController> _logger;
        private readonly IPayersService _payersService;

        public PayersController(ILogger<PayersController> logger, IPayersService payersService)
        {
            _logger = logger;
            _payersService = payersService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDeletePayerInfo([FromBody] InsuranceCompaniesDto request)
        {
            var result = await _payersService.AddUpdateDeletePayerInfo(request);

            return Ok(result);
        }

        [HttpPost("[action]/{OrgId}")]
        public async Task<IActionResult> GetAllPayerInfoDetails(int OrgId, PageFilterDto filter)
        {
            var result = await _payersService.GetAllPayerInfoDetails(OrgId, filter);
            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetPayerInfoById(int id)
        {
            var result = await _payersService.GetPayerInfoById(id);

            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetPayerList()
        {
            var result = await _payersService.GetPayerList();

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> SetActiveInactivePayer([FromBody] SetActiveInactivePayer request)
        {
            var result = await _payersService.SetActiveInactivePayer(request);
            return Ok(result);
        }
    }
}
