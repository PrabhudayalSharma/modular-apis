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
    public class ApplicationApiBuilderController : ControllerBase
    {
        private readonly ILogger<ApplicationApiBuilderController> _logger;
        private readonly IApiBuilderService _apiBuilderService;

        private static readonly string scriptSeparator = Environment.NewLine
            + "GO"
            + Environment.NewLine
            + "/*--------------------------------------------*/"
            + Environment.NewLine
            + "GO"
            + Environment.NewLine;

        private static readonly string codeSeparator = Environment.NewLine
            + "/*--------------------------------------------*/"
            + Environment.NewLine;

        public ApplicationApiBuilderController(ILogger<ApplicationApiBuilderController> logger, IApiBuilderService apiBuilderService)
        {
            _logger = logger;
            _apiBuilderService = apiBuilderService;
        }

        [HttpPost("[action]")]
        public IActionResult GetMasterResources([FromBody] ApiBuildRequestDto model)
        {
            var result = _apiBuilderService.GetMasterResources(model.TableSchema, model.TableName, model.ModuleName, model.SpPrefix);

            return Ok(GetCompiledData(result, codeSeparator));
        }

        [HttpPost("[action]")]
        public IActionResult GetOrgResources([FromBody] ApiBuildRequestDto model)
        {
            var result = _apiBuilderService.GetOrgResources(model.TableSchema, model.TableName, model.ModuleName, model.SpPrefix);

            return Ok(GetCompiledData(result, codeSeparator));

            //var requests = new List<ApiBuildRequestDto>
            //{
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterAppointmentType" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterCardType" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterClaimStatus" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterColors" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterCountries" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterDegree" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterDiagnosisCode" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterDocumentType" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterEthinicity" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterGender" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterGenderExpression" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterLanguage" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterLocations" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterMaritalStatus" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterModifiers" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterPayRollgroups" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterPrescribeClinician" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterPronouns" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterRace" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterRecurringSchedule" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterReferalSource" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterScreeningType" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterServices" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterSpecialitys" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterSuffix" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "mst", TableName = "MasterWeekDays" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "prog", TableName = "MasterDiagnosisDisease" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "prog", TableName = "MasterDiagnosisPlan" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "prog", TableName = "MasterDiagnosisStatus" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "prog", TableName = "MasterLabsTestType" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "prog", TableName = "MasterLateCancellationPlan" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "prog", TableName = "MasterModality" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "prog", TableName = "MasterPsychotherapy" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "prog", TableName = "MasterTerminationReason" },
            //    new ApiBuildRequestDto { ModuleName = "Master", SpPrefix = "adm", TableSchema = "prog", TableName = "MentalStatusExamination" },
            //};

            //var baseDirectoryPath = @"C:\Users\dineshmaind.SDEICHD0\Desktop\code-work";

            //foreach (var item in requests)
            //{
            //    var dtoClassPath = System.IO.Path.Combine(baseDirectoryPath, "Models", $"{item.TableName}Dto.cs");
            //    var interfacePath = System.IO.Path.Combine(baseDirectoryPath, "Interfaces", $"I{item.TableName}Service.cs");
            //    var servicePath = System.IO.Path.Combine(baseDirectoryPath, "Services", $"{item.TableName}Service.cs");
            //    var controllerPath = System.IO.Path.Combine(baseDirectoryPath, "Controllers", $"{item.TableName}Controller.cs");

            //    var data = _apiBuilderService.GetOrgResources(item.TableSchema, item.TableName, item.ModuleName, item.SpPrefix).Data;

            //    System.IO.File.WriteAllText(dtoClassPath, data[0], System.Text.Encoding.UTF8);
            //    System.IO.File.WriteAllText(interfacePath, data[1], System.Text.Encoding.UTF8);
            //    System.IO.File.WriteAllText(servicePath, data[2], System.Text.Encoding.UTF8);
            //    System.IO.File.WriteAllText(controllerPath, data[3], System.Text.Encoding.UTF8);
            //}

            //return Ok();
        }

        [HttpPost("[action]")]
        public IActionResult GetMasterProcedures([FromBody] ApiBuildRequestDto model)
        {
            var result = _apiBuilderService.GetMasterProcedures(model.TableSchema, model.TableName, model.SpPrefix);

            return Ok(GetCompiledData(result, scriptSeparator));
        }

        [HttpPost("[action]")]
        public IActionResult GetOrgProcedures([FromBody] ApiBuildRequestDto model)
        {
            var result = _apiBuilderService.GetOrgProcedures(model.TableSchema, model.TableName, model.SpPrefix);

            return Ok(GetCompiledData(result, scriptSeparator));
        }

        private static string GetCompiledData(AppResponse<List<string>> result, string separator)
        {
            return string.Join(separator, result.Data);
        }
    }
}
