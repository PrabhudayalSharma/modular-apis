using App.Common.Models;
using App.Core.Interfaces.Utilities;
using App.Core.Models.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace WebUI.Controllers.Utility
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class FormFieldsController : ControllerBase
    {
        private readonly ILogger<FormFieldsController> _logger;
        private readonly IFormFieldsService _formFieldsService;

        private static readonly string codeSeparator = Environment.NewLine
            + "/*--------------------------------------------*/"
            + Environment.NewLine;

        public FormFieldsController(ILogger<FormFieldsController> logger, IFormFieldsService formFieldsService)
        {
            _logger = logger;
            _formFieldsService = formFieldsService;
        }

        [HttpGet("[action]/{tableSchema}/{tableName}")]
        public IActionResult GetMasterFormFields(string tableSchema, string tableName)
        {
            var result = _formFieldsService.GetMasterFormFields(tableSchema, tableName);

            return Ok(GetCompiledData(result, codeSeparator));
        }

        [HttpGet("[action]/{tableSchema}/{tableName}")]
        public IActionResult GetOrgFormFields(string tableSchema, string tableName)
        {
            var result = _formFieldsService.GetOrgFormFields(tableSchema, tableName);

            return Ok(GetCompiledData(result, codeSeparator));
        }

        [HttpPost("[action]")]
        public IActionResult GenerateMasterUIComponents(FormFieldRequestDto request)
        {
            var result = _formFieldsService.GenerateMasterUIComponents(request);

            return Ok(result);
        }

        [HttpPost("[action]")]
        public IActionResult GenerateOrgUIComponents(FormFieldRequestDto request)
        {
            var result = _formFieldsService.GenerateOrgUIComponents(request);

            return Ok(result);
        }

        private static string GetCompiledData(AppResponse<List<string>> result, string separator)
        {
            return string.Join(separator, result.Data);
        }
    }
}
