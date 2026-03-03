using App.Core.Interfaces.Agency;
using App.Core.Models.Agency.SupportTicket;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class SupportTicketController : ControllerBase
    {
        private readonly ILogger<SupportTicketController> _logger;
        private readonly ISupportTicketService _supportTicketService;

        public SupportTicketController(ILogger<SupportTicketController> logger, ISupportTicketService supportTicketService)
        {
            _logger = logger;
            _supportTicketService = supportTicketService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddAgencySupportTicket([FromBody] AddSupportTicketDto addTicketDto)
        {
            var result = await _supportTicketService.AddAgencySupportTicket(addTicketDto);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> GetSupportTicketListByAgency([FromBody] SupportTicketFilterDto filter)
        {
            var result = await _supportTicketService.GetSupportTicketListByAgency(filter);
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetSupportTicketCount()
        {
            var result = await _supportTicketService.GetSupportTicketCount();
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> DeleteIsReadStatusTicketStatus(CloseTicketDto closeTicketDto)
        {
            var result = await _supportTicketService.DeleteIsReadStatusTicketStatus(closeTicketDto);
            return Ok(result);
        }
        [HttpGet("[action]/{OrganizationId}")]
        public async Task<IActionResult> GetOrganizationAccountNumber(int OrganizationId)
        {
            var result = await _supportTicketService.GetOrganizationAccountNumber(OrganizationId);
            return Ok(result);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> AddSupportTicketComment(AddSupportTicketCommentDto addCommentDto)
        {
            var result = await _supportTicketService.AddTicketComment(addCommentDto);
            return Ok(result);
        }
        [HttpGet("[action]/{supportTicketId}")]
        public async Task<IActionResult> GetSupportTicketDetailsById(int supportTicketId)
        {
            var result = await _supportTicketService.GetSupportTicketDetailsById(supportTicketId);
            return Ok(result);
        }
    }
}