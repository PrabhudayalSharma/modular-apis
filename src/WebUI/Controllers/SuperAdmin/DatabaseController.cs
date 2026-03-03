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
    public class DatabaseController : ControllerBase
    {
        private readonly ILogger<DatabaseController> _logger;
        private readonly IDatabaseService _databaseService;

        public DatabaseController(ILogger<DatabaseController> logger, IDatabaseService databaseService)
        {
            _logger = logger;
            _databaseService = databaseService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> AddUpdateDatabase([FromBody] DatabaseDto databaseDto)
        {
            var result = await _databaseService.AddUpdateDatabase(databaseDto);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetAllDataBaseList([FromBody] PageFilterDto filter)
        {
            var result = await _databaseService.GetAllDataBaseDetails(filter);

            return Ok(result);
        }

        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetDatabaseById(int id)
        {
            var result = await _databaseService.GetDatabaseById(id);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> SetActiveInactiveDatabase(DatabaseActiveDto databaseActiveDto)
        {
            var result = await _databaseService.SetActiveInactiveDatabase(databaseActiveDto);

            return Ok(result);
        }

        //[HttpGet("[action]/{id}")]
        //public async Task<IActionResult> GetDatabaseById(int id)
        //{
        //    var result = await _databaseService.GetDatabaseById(id);

        //    return Ok(result);
        //}

        //[HttpPost("[action]/{id}")]
        //public async Task<IActionResult> DeleteDataBase(int id)
        //{
        //    var result = await _databaseService.DeleteDatabase(id);

        //    return Ok(result);
        //}
    }
}