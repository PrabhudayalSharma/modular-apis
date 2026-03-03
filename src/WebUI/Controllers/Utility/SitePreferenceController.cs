using App.Common.Interfaces;
using App.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebUI.Controllers.Utility
{
    [Route("api/[controller]")]
    [ApiController]
    public class SitePreferenceController : ControllerBase
    {
        private readonly ILogger<SitePreferenceController> _logger;
        private readonly ISitePreferenceService _sitePreferenceService;

        public SitePreferenceController(ILogger<SitePreferenceController> logger, ISitePreferenceService sitePreferenceService)
        {
            _logger = logger;
            _sitePreferenceService = sitePreferenceService;
        }

        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<List<SitePreferenceDto>> GetPreferences(string site_keys)
        {
            return await Task.FromResult(_sitePreferenceService.GetPreferences(site_keys));
        }

        [HttpPost("[action]")]
        public async Task<int> UpdatePreference([FromBody] SitePreferenceDto model)
        {
            return await Task.FromResult(_sitePreferenceService.UpdatePreference(model));
        }
    }
}
