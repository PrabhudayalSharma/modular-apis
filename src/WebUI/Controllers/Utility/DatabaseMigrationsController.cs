using App.Core.Apps.DatabaseMigrations.Models;
using App.Core.Apps.DatabaseMigrations.Query;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebUI.Controllers.Utility
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public sealed class DatabaseMigrationsController : ControllerBase
    {
        private readonly ILogger<DatabaseMigrationsController> _logger;
        private readonly IMediator _mediator;

        public DatabaseMigrationsController(ILogger<DatabaseMigrationsController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpGet("[action]")]
        public async Task<IEnumerable<string>> GetDatabaseMigrations()
        {
            return await _mediator.Send(new GetDatabaseMigrationsQuery { });
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GenerateMigrationScript([FromBody] MigrationRangeDto model)
        {
            var result = await _mediator.Send(new GenerateMigrationScriptQuery
            {
                MigrationRange = model
            });

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IEnumerable<string>> GetOrgDatabaseMigrations()
        {
            return await _mediator.Send(new GetOrgDatabaseMigrationsQuery { });
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GenerateOrgMigrationScript([FromBody] MigrationRangeDto model)
        {
            var result = await _mediator.Send(new GenerateOrgMigrationScriptQuery
            {
                MigrationRange = model
            });

            return Ok(result);
        }
    }
}
