using App.Core.Apps.AppHealth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace WebUI.Controllers.Utility
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public sealed class AppHealthController : ControllerBase
    {
        private readonly ILogger<AppHealthController> _logger;
        private readonly IMediator _mediator;

        public AppHealthController(ILogger<AppHealthController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<bool> Get()
        {
            return await _mediator.Send(new AppHealthQuery { });
        }
    }
}
