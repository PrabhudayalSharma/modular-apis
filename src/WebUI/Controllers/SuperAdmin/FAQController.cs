

using App.Common.Models;
using App.Core.Interfaces.SuperAdmin;
using App.Core.Models.SuperAdmin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.SuperAdmin
{
    [Route("api/[controller]")]
    [ApiController]
    public class FAQController : ControllerBase
    {
        private readonly ILogger<FAQController> _logger;
        private readonly IMasterFAQService _FAQService;

        public FAQController(ILogger<FAQController> logger, IMasterFAQService FAQService)
        {
            _logger = logger;
            _FAQService = FAQService;
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDeleteFAQ([FromBody] MasterFAQDto superAdminDto)
        {
            var result = await _FAQService.AddUpdateDeleteFAQS(superAdminDto);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetAllFAQList([FromBody] PageFilterDto filter)
        {
            var result = await _FAQService.GetAllFAQList(filter);

            return Ok(result);
        }
    }
}
