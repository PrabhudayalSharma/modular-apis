using App.Common.Models;
using App.Core.Interfaces.Agency;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuditLogController : ControllerBase
    {
        private readonly ILogger<AuditLogController> _logger;
        private readonly IAuditLogService _auditLogService;

        public AuditLogController(ILogger<AuditLogController> logger, IAuditLogService auditLogService)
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

