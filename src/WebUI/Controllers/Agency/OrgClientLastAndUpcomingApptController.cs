using App.Core.Interfaces.Agency;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrgClientLastAndUpcomingApptController : ControllerBase
    {
        private readonly ILogger<OrgClientLastAndUpcomingApptController> _logger;
        private readonly IOrgClientLastAndUpcomingApptService _appointmentService;

        public OrgClientLastAndUpcomingApptController(ILogger<OrgClientLastAndUpcomingApptController> logger, IOrgClientLastAndUpcomingApptService appointmentService)
        {
            _logger = logger;
            _appointmentService = appointmentService;
        }
        [HttpGet("{clientId}/{organizationId}")]
        public async Task<IActionResult> GetLastAndUpcomingAppointments(int clientId, int organizationId)
        {
            var result = await _appointmentService.GetClientLastAndUpcomingAppointments(clientId, organizationId);
            return Ok(result);
        }
    }
}
