using App.Core.Interfaces.Agency;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace WebUI.Controllers.Agency
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneratePdfController : ControllerBase
    {
        private readonly ILogger<GeneratePdfController> _logger;
        private readonly IGeneratePDFService _generatePDFService;

        public GeneratePdfController(ILogger<GeneratePdfController> logger, IGeneratePDFService generatePDFService)
        {
            _logger = logger;
            _generatePDFService = generatePDFService;
        }

        [HttpGet("[action]")]
        [AllowAnonymous]
        public async Task<IActionResult> GetTemplatePDFData()
        {
            try
            {

                var pdfStream = await _generatePDFService.GeneratePdffromTemplate();

                return File(pdfStream, contentType: "application/pdf", fileDownloadName: "data.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                throw;
            }
        }

        [HttpPost("[action]")]
        [AllowAnonymous]
        public async Task<IActionResult> GeneratePdffromHtml([FromBody] string htmlContent)
        {
            try
            {

                var pdfStream = await _generatePDFService.GeneratePdffromHtml(htmlContent);

                return File(pdfStream, contentType: "application/pdf", fileDownloadName: "data.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                throw;
            }
        }


    }
}
