using App.Common.Models;
using App.Core.Interfaces.Agency.Coding;
using App.Core.Models.Agency.Procedures;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency.Coding
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class ProcedureController : ControllerBase
    {
        private readonly ILogger<ProcedureController> _logger;
        private readonly IProcedureService _procedureService;

        public ProcedureController(ILogger<ProcedureController> logger, IProcedureService procedureService)
        {
            _logger = logger;
            _procedureService = procedureService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDeleteProcedure(ProcedureRequestDto procedureDtos)
        {
            var result = await _procedureService.AddUpdateProcedure(procedureDtos);

            return Ok(result);
        }

        [HttpPost("[action]/{OrgId}")]
        public async Task<IActionResult> GetProcedureList(int OrgId, PageFilterDto filterDto)
        {
            var result = await _procedureService.GetProcedureList(OrgId, filterDto);

            return Ok(result);
        }

        [HttpGet("[action]/{ProcedureAppointmentId}")]
        public async Task<IActionResult> GetProcedureById(int ProcedureAppointmentId)
        {
            var result = await _procedureService.GetProcedureById(ProcedureAppointmentId);

            return Ok(result);
        }
    }
}
