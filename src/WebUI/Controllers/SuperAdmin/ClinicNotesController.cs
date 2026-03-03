using App.Common.Models;
using App.Core.Interfaces.SuperAdmin;
using App.Core.Models.SuperAdmin.ClinicNotes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.SuperAdmin
{
    [Route("api/[controller]")]
    [ApiController]
    //[AllowAnonymous]
    public class ClinicNotesController : ControllerBase
    {
        private readonly ILogger<ClinicNotesController> _logger;
        private readonly IClinicNotesService _clinicNotesService;

        public ClinicNotesController(ILogger<ClinicNotesController> logger, IClinicNotesService clinicNotesService)
        {
            _logger = logger;
            _clinicNotesService = clinicNotesService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDeleteClinicNotes([FromBody] ClinicNotesDto clinicNotesDto)
        {
            var result = await _clinicNotesService.AddUpdateDeleteClinicNotes(clinicNotesDto);

            return Ok(result);
        }

        [HttpPost("[action]/{OrgId}")]
        public async Task<IActionResult> GetAllClinicNotesByOrgId(int OrgId, PageFilterDto filter)
        {
            var result = await _clinicNotesService.GetAllClinicNotesByOrgId(OrgId, filter);
            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetClinicNotesById(int id)
        {
            var result = await _clinicNotesService.GetClinicNotesById(id);

            return Ok(result);
        }
    }
}

