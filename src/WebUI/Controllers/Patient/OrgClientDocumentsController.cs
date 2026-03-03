using App.Common.Models;
using App.Core.Interfaces.Patient;
using App.Core.Models.Patient.OrgClientDocuments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Patient
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrgClientDocumentsController : ControllerBase
    {
        private readonly ILogger<OrgClientDocumentsController> _logger;
        private readonly IOrgClientDocumentsService _orgClientDocumentsService;

        public OrgClientDocumentsController(ILogger<OrgClientDocumentsController> logger, IOrgClientDocumentsService orgClientDocumentsService)
        {
            _logger = logger;
            _orgClientDocumentsService = orgClientDocumentsService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDeleteOrgClientDocuments([FromBody] OrgClientsDocumentsDto clientDto)
        {
            var result = await _orgClientDocumentsService.AddUpdateDeleteOrgClientDocuments(clientDto);
            return Ok(result);
        }

        [HttpPost("[action]/{clientId}")]
        public async Task<IActionResult> GetAllOrgClientDocumentsList(PageFilterDto request, int clientId, int documentypeId, int orgMemberId)
        {
            var result = await _orgClientDocumentsService.GetAllOrgClientDocumentsList(request, clientId, documentypeId, orgMemberId);
            return Ok(result);
        }
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetOrgClientDocumentsById(int id)
        {
            var result = await _orgClientDocumentsService.GetOrgClientDocumentsById(id);
            return Ok(result);
        }
    }
}
