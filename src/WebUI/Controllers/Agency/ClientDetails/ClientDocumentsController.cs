using App.Common.Models;
using App.Core.Interfaces.Agency.ClientDetails;
using App.Core.Models.Agency.ClientDetails;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency.ClientDetails
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class ClientDocumentsController : ControllerBase
    {
        private readonly ILogger<ClientDocumentsController> _logger;
        private readonly IClientDocumentsService _clientDocumentsService;

        public ClientDocumentsController(ILogger<ClientDocumentsController> logger, IClientDocumentsService clientDocumentsService)
        {
            _logger = logger;
            _clientDocumentsService = clientDocumentsService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateClientDocuments([FromBody] ClientsDocumentsDto documentsDto)
        {
            var result = await _clientDocumentsService.AddUpdateClientDocuments(documentsDto);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetAllClientInfo(int clientId, int docTypeId, [FromBody] PageFilterDto filter)
        {
            var result = await _clientDocumentsService.GetClientDocList(clientId, docTypeId, filter);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetClientDocumentById(int id)
        {
            var result = await _clientDocumentsService.GetClientDocumentById(id);

            return Ok(result);
        }
    }
}
