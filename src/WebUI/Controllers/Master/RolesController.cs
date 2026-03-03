using App.Common.Models;
using App.Core.Interfaces.Master;
using App.Core.Models.Master;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly ILogger<RolesController> _logger;
        private readonly IRolesService _rolesService;

        public RolesController
        (
            ILogger<RolesController> logger,
            IRolesService rolesService
        )
        {
            _logger = logger;
            _rolesService = rolesService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddRoles(RolesDto model)
        {
            var result = await _rolesService.AddRoles(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateRoles(RolesDto model)
        {
            var result = await _rolesService.UpdateRoles(model);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetRolesList(PageFilterDto model)
        {
            var result = await _rolesService.GetRolesList(model);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetRolesById(int id)
        {
            var result = await _rolesService.GetRolesById(id);

            return Ok(result);
        }

        [HttpPost("[action]/{id}")]
        public async Task<IActionResult> DeleteRoles(int id)
        {
            var result = await _rolesService.DeleteRoles(id);

            return Ok(result);
        }
    }
}