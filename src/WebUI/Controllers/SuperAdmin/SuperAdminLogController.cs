using App.Common.Models;
using App.Core.Interfaces.SuperAdmin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.SuperAdmin
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class SuperAdminLogController : ControllerBase
    {
        private readonly ILogger<SuperAdminLogController> _logger;
        private readonly ISuperAdminLogService _auditLogService;

        public SuperAdminLogController(ILogger<SuperAdminLogController> logger, ISuperAdminLogService auditLogService)
        {
            _logger = logger;
            _auditLogService = auditLogService;
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> GetAuditLogList(PageFilterDto filter)
        {
            var result = await _auditLogService.GetAuditLogList(filter);

            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> GetLoginLogList(PageFilterDto filter)
        {
            var result = await _auditLogService.GetLoginLogList(filter);

            return Ok(result);
        }
    }
}
