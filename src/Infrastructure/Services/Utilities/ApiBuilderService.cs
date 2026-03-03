using App.Common.Attributes;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Utilities;
using App.Core.Models.Utilities;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Infrastructure.Services.Utilities
{
    [TransientService]
    public class ApiBuilderService : IApiBuilderService
    {
        private readonly IDapperContext _dapperContext;

        public ApiBuilderService(IDapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public AppResponse<List<string>> GetMasterResources(string tableSchema, string tableName, string moduleName, string spPrefix)
        {
            return GetResources(_dapperContext.CreateMasterConnection(), "[dbo].[usp_utilGetFormFields]", tableSchema, tableName, "CreateMasterConnection", moduleName, spPrefix);
        }

        public AppResponse<List<string>> GetOrgResources(string tableSchema, string tableName, string moduleName, string spPrefix)
        {
            return GetResources(_dapperContext.CreateOrganizationConnection(), "[dbo].[usp_utilGetFormFields]", tableSchema, tableName, "CreateOrganizationConnection", moduleName, spPrefix);
        }

        public AppResponse<List<string>> GetMasterProcedures(string tableSchema, string tableName, string spPrefix)
        {
            return GetProcedures(_dapperContext.CreateMasterConnection(), "[dbo].[usp_utilGetFormFields]", tableSchema, tableName, spPrefix);
        }

        public AppResponse<List<string>> GetOrgProcedures(string tableSchema, string tableName, string spPrefix)
        {
            return GetProcedures(_dapperContext.CreateOrganizationConnection(), "[dbo].[usp_utilGetFormFields]", tableSchema, tableName, spPrefix);
        }

        private static AppResponse<List<string>> GetResources(IDbConnection dbConnection, string procedureName, string tableSchema, string tableName, string dapperFunctionName, string moduleName, string spPrefix)
        {
            var dbParams = new
            {
                table_schema = tableSchema,
                table_name = tableName,
            };

            var formFields = dbConnection.Query<FormFieldDto>
            (
                procedureName,
                dbParams,
                commandType: CommandType.StoredProcedure
            ).AsList();

            if (formFields.Count == 0)
                return AppResponse.Success(new List<string>());

            //var moduleName = "Master";

            var dtoNamespaceName = "App.Core.Models." + moduleName;

            var interfaceNamespace = "App.Core.Interfaces." + moduleName;
            var interfaceImports = new List<string>
            {
                "using App.Common.Models;",
                "using App.Core.Models." + moduleName + ";",
                "using System.Threading.Tasks;",
            };

            //var spPrefix = "adm";
            var serviceNamespace = "Infrastructure.Services." + moduleName;
            var serviceImports = new List<string>
            {
                "using App.Common.Attributes;",
                "using App.Common.Constants;",
                "using App.Common.Helpers;",
                "using App.Common.Interfaces;",
                "using App.Common.Models;",
                "using App.Core.Interfaces." + moduleName + ";",
                "using App.Core.Models." + moduleName + ";",
                "using Dapper;",
                "using System.Data;",
                "using System.Linq;",
                "using System.Threading.Tasks;",
            };

            var controllerNamespace = "WebUI.Controllers." + moduleName;
            var controllerImports = new List<string>
            {
                "using App.Common.Models;",
                "using App.Core.Interfaces." + moduleName + ";",
                "using App.Core.Models." + moduleName + ";",
                "using Microsoft.AspNetCore.Mvc;",
                "using Microsoft.Extensions.Logging;",
                "using System.Threading.Tasks;",
            };

            var properties = formFields
                .Select(x => x.COLUMN_NAME)
                .ToList();

            var items = new List<string>
            {
                GetDtoClass(tableName, dtoNamespaceName, formFields),
                GetServiceInterface(tableName, interfaceNamespace, interfaceImports),
                GetServiceClass(tableName, serviceNamespace, serviceImports, properties, spPrefix, dapperFunctionName),
                GetControllerClass(tableName, controllerNamespace, controllerImports),
            };

            return AppResponse.Success(items);
        }

        private static AppResponse<List<string>> GetProcedures(IDbConnection dbConnection, string procedureName, string tableSchema, string tableName, string spPrefix)
        {
            var dbParams = new
            {
                table_schema = tableSchema,
                table_name = tableName,
            };

            var formFields = dbConnection.Query<FormFieldDto>
            (
                procedureName,
                dbParams,
                commandType: CommandType.StoredProcedure
            ).AsList();

            if (formFields.Count == 0)
                return AppResponse.Success(new List<string>());

            var columnNames = formFields
                .Select(x => x.COLUMN_NAME)
                .ToList();

            var items = new List<string>
            {
                GetGetByIdProcedure(tableSchema, tableName, spPrefix, columnNames),
                GetGetListProcedure(tableSchema, tableName, spPrefix, columnNames),
                columnNames.Count > 2
                    ? GetSaveProcedureMoreThanTwoColumns(tableSchema, tableName, spPrefix, formFields)
                    : GetSaveProcedure(tableSchema, tableName, spPrefix, columnNames),
            };

            return AppResponse.Success(items);
        }

        private static string GetTitle(string columnName)
        {
            var sbFieldName = new StringBuilder();
            sbFieldName.Append(columnName[0].ToString().ToUpper());

            for (int x = 1; x < columnName.Length; x++)
            {
                var isCapital = (columnName[x] != columnName[x].ToString().ToLower()[0]);
                var isPrevCapital = (columnName[x - 1] != columnName[x - 1].ToString().ToLower()[0]);
                sbFieldName.Append((isCapital && !isPrevCapital) ? (" " + columnName[x]) : columnName[x]);
            }

            return sbFieldName
                .ToString()
                .TrimStart();
        }

        private static string GetCamelCaseName(string filedName)
        {
            if (string.IsNullOrWhiteSpace(filedName))
                return string.Empty;

            return $"{filedName[0].ToString().ToLower()}{filedName.Substring(1, filedName.Length - 1)}";
        }

        private static string GetControllerClass(string tableName, string controllerNamespace, List<string> controllerImports)
        {
            var lines = new List<string>();

            foreach (var controllerImport in controllerImports)
                lines.Add(controllerImport);

            if (lines.Count > 0)
                lines.Add("");

            var controllerName = tableName + "Controller";
            var serviceName = "I" + tableName + "Service";
            var serviceInjectedVariableName = GetCamelCaseName(tableName) + "Service";
            var serviceVariableName = "_" + GetCamelCaseName(tableName) + "Service";

            lines.Add("namespace " + controllerNamespace);
            lines.Add("{");
            lines.Add("    [Route(\"api/[controller]\")]");
            lines.Add("    [ApiController]");
            lines.Add("    public class " + controllerName + " : ControllerBase");
            lines.Add("    {");
            lines.Add("        private readonly ILogger<" + controllerName + "> _logger;");
            lines.Add("        private readonly " + serviceName + " " + serviceVariableName + ";");
            lines.Add("");
            lines.Add("        public " + controllerName);
            lines.Add("        (");
            lines.Add("            ILogger<" + controllerName + "> logger,");
            lines.Add("            " + serviceName + " " + serviceInjectedVariableName);
            lines.Add("        )");
            lines.Add("        {");
            lines.Add("            _logger = logger;");
            lines.Add("            " + serviceVariableName + " = " + serviceInjectedVariableName + ";");
            lines.Add("        }");
            lines.Add("");
            lines.Add("        [HttpPost(\"[action]\")]");
            lines.Add("        public async Task<IActionResult> Add" + tableName + "(" + tableName + "Dto model)");
            lines.Add("        {");
            lines.Add("            var result = await " + serviceVariableName + ".Add" + tableName + "(model);");
            lines.Add("");
            lines.Add("            return Ok(result);");
            lines.Add("        }");
            lines.Add("");
            lines.Add("        [HttpPost(\"[action]\")]");
            lines.Add("        public async Task<IActionResult> Update" + tableName + "(" + tableName + "Dto model)");
            lines.Add("        {");
            lines.Add("            var result = await " + serviceVariableName + ".Update" + tableName + "(model);");
            lines.Add("");
            lines.Add("            return Ok(result);");
            lines.Add("        }");
            lines.Add("");
            lines.Add("        [HttpPost(\"[action]\")]");
            lines.Add("        public async Task<IActionResult> Get" + tableName + "List(PageFilterDto model)");
            lines.Add("        {");
            lines.Add("            var result = await " + serviceVariableName + ".Get" + tableName + "List(model);");
            lines.Add("");
            lines.Add("            return Ok(result);");
            lines.Add("        }");
            lines.Add("");
            lines.Add("        [HttpGet(\"[action]/{id}\")]");
            lines.Add("        public async Task<IActionResult> Get" + tableName + "ById(int id)");
            lines.Add("        {");
            lines.Add("            var result = await " + serviceVariableName + ".Get" + tableName + "ById(id);");
            lines.Add("");
            lines.Add("            return Ok(result);");
            lines.Add("        }");
            lines.Add("");
            lines.Add("        [HttpPost(\"[action]/{id}\")]");
            lines.Add("        public async Task<IActionResult> Delete" + tableName + "(int id)");
            lines.Add("        {");
            lines.Add("            var result = await " + serviceVariableName + ".Delete" + tableName + "(id);");
            lines.Add("");
            lines.Add("            return Ok(result);");
            lines.Add("        }");
            lines.Add("    }");
            lines.Add("}");

            return string.Join(Environment.NewLine, lines);
        }

        private static string GetServiceClass(string tableName, string serviceNamespace, List<string> serviceImports, List<string> properties, string spPrefix, string dapperFunctionName)
        {
            if (!properties.Any())
                return string.Empty;

            var firstProperty = properties[0];

            var lines = new List<string>();

            foreach (var serviceImport in serviceImports)
                lines.Add(serviceImport);

            if (lines.Count > 0)
                lines.Add("");

            lines.Add("namespace " + serviceNamespace);
            lines.Add("{");
            lines.Add("    [TransientService]");
            lines.Add("    public class " + tableName + "Service : I" + tableName + "Service");
            lines.Add("    {");
            lines.Add("        private readonly IDapperContext _dapperContext;");
            lines.Add("        private readonly ICurrentUserService _currentUserService;");
            lines.Add("");
            lines.Add("        public " + tableName + "Service(IDapperContext dapperContext, ICurrentUserService currentUserService)");
            lines.Add("        {");
            lines.Add("            _dapperContext = dapperContext;");
            lines.Add("            _currentUserService = currentUserService;");
            lines.Add("        }");
            lines.Add("");
            lines.Add("        public async Task<AppResponse<" + tableName + "Dto>> Add" + tableName + "(" + tableName + "Dto model)");
            lines.Add("        {");
            lines.Add("            using var connection = _dapperContext." + dapperFunctionName + "();");
            lines.Add("");
            lines.Add("            var dbParams = new");
            lines.Add("            {");

            foreach (var property in properties)
                lines.Add("                " + property + " = model." + property + ",");

            lines.Add("                UserId = _currentUserService.UserId,");
            lines.Add("                IpAddress = _currentUserService.IpAddress,");
            lines.Add("                Action = \"A\"");
            lines.Add("            };");
            lines.Add("");
            lines.Add("            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>");
            lines.Add("            (");
            lines.Add("                DapperConstants.usp_" + spPrefix + "Save" + tableName.Replace("Master", string.Empty) + ",");
            lines.Add("                dbParams,");
            lines.Add("                commandType: CommandType.StoredProcedure");
            lines.Add("            );");
            lines.Add("");
            lines.Add("            if (result == null)");
            lines.Add("                return AppResponse.Fail(model, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);");
            lines.Add("");
            lines.Add("            if (!result.IsSuccess)");
            lines.Add("                return AppResponse.Fail(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));");
            lines.Add("");
            lines.Add("            model." + firstProperty + " = result.Data;");
            lines.Add("");
            lines.Add("            return AppResponse.Success(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));");
            lines.Add("        }");
            lines.Add("");
            lines.Add("        public async Task<AppResponse<" + tableName + "Dto>> Update" + tableName + "(" + tableName + "Dto model)");
            lines.Add("        {");
            lines.Add("            using var connection = _dapperContext." + dapperFunctionName + "();");
            lines.Add("");
            lines.Add("            var dbParams = new");
            lines.Add("            {");

            foreach (var property in properties)
                lines.Add("                " + property + " = model." + property + ",");

            lines.Add("                UserId = _currentUserService.UserId,");
            lines.Add("                IpAddress = _currentUserService.IpAddress,");
            lines.Add("                Action = \"U\"");
            lines.Add("            };");
            lines.Add("");
            lines.Add("            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>");
            lines.Add("            (");
            lines.Add("                DapperConstants.usp_" + spPrefix + "Save" + tableName.Replace("Master", string.Empty) + ",");
            lines.Add("                dbParams,");
            lines.Add("                commandType: CommandType.StoredProcedure");
            lines.Add("            );");
            lines.Add("");
            lines.Add("            if (result == null)");
            lines.Add("                return AppResponse.Fail(model, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);");
            lines.Add("");
            lines.Add("            if (!result.IsSuccess)");
            lines.Add("                return AppResponse.Fail(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));");
            lines.Add("");
            lines.Add("            return AppResponse.Success(model, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));");
            lines.Add("        }");
            lines.Add("");
            lines.Add("        public async Task<PagedResultDto<" + tableName + "Dto>> Get" + tableName + "List(PageFilterDto model)");
            lines.Add("        {");
            lines.Add("            using var connection = _dapperContext." + dapperFunctionName + "();");
            lines.Add("");
            lines.Add("            var dbParams = new");
            lines.Add("            {");
            lines.Add("                PageNumber = model.PageNumber,");
            lines.Add("                PageSize = model.PageSize,");
            lines.Add("                SortColumn = model.SortColumn,");
            lines.Add("                SortOrder = model.SortOrder,");
            lines.Add("                SearchText = model.SearchText,");
            lines.Add("            };");
            lines.Add("");
            lines.Add("            var result = (");
            lines.Add("                await connection.QueryAsync<" + tableName + "Dto>");
            lines.Add("                (");
            lines.Add("                    DapperConstants.usp_" + spPrefix + "Get" + tableName.Replace("Master", string.Empty) + "List,");
            lines.Add("                    dbParams,");
            lines.Add("                    commandType: CommandType.StoredProcedure");
            lines.Add("                )");
            lines.Add("            ).AsList();");
            lines.Add("");
            lines.Add("            return new PagedResultDto<" + tableName + "Dto>");
            lines.Add("            {");
            lines.Add("                Records = result,");
            lines.Add("                PageNumber = model.PageNumber,");
            lines.Add("                PageSize = model.PageSize,");
            lines.Add("                TotalRecords = result.FirstOrDefault()?.TotalRecords ?? 0,");
            lines.Add("            };");
            lines.Add("        }");
            lines.Add("");
            lines.Add("        public async Task<AppResponse<" + tableName + "Dto>> Get" + tableName + "ById(int id)");
            lines.Add("        {");
            lines.Add("            using var connection = _dapperContext." + dapperFunctionName + "();");
            lines.Add("");
            lines.Add("            var dbParams = new");
            lines.Add("            {");
            lines.Add("                " + properties.FirstOrDefault() + " = id,");
            lines.Add("            };");
            lines.Add("");
            lines.Add("            var result = await connection.QueryFirstOrDefaultAsync<" + tableName + "Dto>");
            lines.Add("            (");
            lines.Add("                DapperConstants.usp_" + spPrefix + "Get" + tableName.Replace("Master", string.Empty) + "ById,");
            lines.Add("                dbParams,");
            lines.Add("                commandType: CommandType.StoredProcedure");
            lines.Add("            );");
            lines.Add("");
            lines.Add("            if (result == null)");
            lines.Add("                return AppResponse.Fail(result, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);");
            lines.Add("");
            lines.Add("            return AppResponse.Success(result);");
            lines.Add("        }");
            lines.Add("");
            lines.Add("        public async Task<AppResponse> Delete" + tableName + "(int id)");
            lines.Add("        {");
            lines.Add("            using var connection = _dapperContext." + dapperFunctionName + "();");
            lines.Add("");
            lines.Add("            var dbParams = new");
            lines.Add("            {");
            lines.Add("                " + properties.FirstOrDefault() + " = id,");
            lines.Add("                UserId = _currentUserService.UserId,");
            lines.Add("                IpAddress = _currentUserService.IpAddress,");
            lines.Add("                Action = \"D\"");
            lines.Add("            };");
            lines.Add("");
            lines.Add("            var result = await connection.QueryFirstOrDefaultAsync<AppResponse<int>>");
            lines.Add("            (");
            lines.Add("                DapperConstants.usp_" + spPrefix + "Save" + tableName.Replace("Master", string.Empty) + ",");
            lines.Add("                dbParams,");
            lines.Add("                commandType: CommandType.StoredProcedure");
            lines.Add("            );");
            lines.Add("");
            lines.Add("            if (result == null)");
            lines.Add("                return AppResponse.Response(false, CommonMessageTemplates.NotFound, HttpStatusCodes.NotFound);");
            lines.Add("");
            lines.Add("            if (!result.IsSuccess)");
            lines.Add("                return AppResponse.Response(result.IsSuccess, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.InternalServerError));");
            lines.Add("");
            lines.Add("            return AppResponse.Response(result.IsSuccess, result.Message, HttpStatusCodesHelper.GetHttpStatusCode(result.StatusCode, HttpStatusCodes.OK));");
            lines.Add("        }");
            lines.Add("    }");
            lines.Add("}");

            return string.Join(Environment.NewLine, lines);
        }

        private static string GetServiceInterface(string tableName, string interfaceNamespace, List<string> interfaceImports)
        {
            var lines = new List<string>();

            foreach (var serviceImport in interfaceImports)
                lines.Add(serviceImport);

            if (lines.Count > 0)
                lines.Add("");

            lines.Add("namespace " + interfaceNamespace);
            lines.Add("{");
            lines.Add("    public interface I" + tableName + "Service");
            lines.Add("    {");
            lines.Add("        Task<AppResponse<" + tableName + "Dto>> Add" + tableName + "(" + tableName + "Dto model);");
            lines.Add("        Task<AppResponse<" + tableName + "Dto>> Update" + tableName + "(" + tableName + "Dto model);");
            lines.Add("        Task<PagedResultDto<" + tableName + "Dto>> Get" + tableName + "List(PageFilterDto model);");
            lines.Add("        Task<AppResponse<" + tableName + "Dto>> Get" + tableName + "ById(int id);");
            lines.Add("        Task<AppResponse> Delete" + tableName + "(int id);");
            lines.Add("    }");
            lines.Add("}");

            return string.Join(Environment.NewLine, lines);
        }

        private static string GetDtoClass(string tableName, string namespaceName, List<FormFieldDto> fields)
        {
            var lines = new List<string>
            {
                "namespace " + namespaceName,
                "{",
                "    public class " + tableName + "Dto",
                "    {",
            };

            foreach (var field in fields)
                lines.Add("        public " + GetColumnType(field.DATA_TYPE, field.IS_NULLABLE) + " " + field.COLUMN_NAME + " { get; set; }");

            if (fields.Any(x => x.COLUMN_NAME != "TotalRecords"))
                lines.Add("        public int TotalRecords { get; set; }");

            lines.Add("    }");
            lines.Add("}");

            return string.Join(Environment.NewLine, lines);
        }

        private static string GetGetByIdProcedure(string tableSchema, string tableName, string spPrefix, List<string> columnNames)
        {
            if (!columnNames.Any())
                return string.Empty;

            var firstColumnName = columnNames.FirstOrDefault();
            var fullTableName = $"[{tableSchema}].[{tableName}]";
            var procedureName = $"[dbo].[usp_{spPrefix}Get{tableName.Replace("Master", string.Empty)}ById]";

            var lines = new List<string>();

            lines.Add("CREATE PROCEDURE " + procedureName + " (@" + firstColumnName + " INT = 0)");
            lines.Add("AS");
            lines.Add("BEGIN");

            for (var x = 0; x < columnNames.Count; x++)
            {
                var columnName = columnNames[x];

                if (x > 0)
                    lines.Add("        , t.[" + columnName + "]");
                else
                    lines.Add("    SELECT t.[" + columnName + "]");
            }

            var auditColumns = new List<string>
            {
                "CreatedBy",
                "CreatedOn",
                "CreatedIpAddress",
                "LastModifiedBy",
                "LastModifiedOn",
                "LastModifiedIpAddress",
                "IsActive",
                "IsDeleted",
                "DeletedBy",
                "DeletedOn",
                "DeletedIpAddress",
            };

            foreach (var item in auditColumns)
            {
                if (!columnNames.Any(x => string.Equals(x, item, StringComparison.InvariantCultureIgnoreCase)))
                    lines.Add("        , t.[" + item + "]");
            }

            lines.Add("    FROM " + fullTableName + " t");
            lines.Add("    WHERE t.[" + firstColumnName + "] = @" + firstColumnName);
            lines.Add("        AND ISNULL(t.[IsActive], 1) = 1");
            lines.Add("        AND ISNULL(t.[IsDeleted], 0) = 0");
            lines.Add("END");

            return string.Join(Environment.NewLine, lines);
        }

        private static string GetGetListProcedure(string tableSchema, string tableName, string spPrefix, List<string> columnNames)
        {
            if (columnNames.Count < 2)
                return string.Empty;

            var secondColumn = columnNames.Skip(1).First();
            var fullTableName = $"[{tableSchema}].[{tableName}]";
            var procedureName = $"[dbo].[usp_{spPrefix}Get{tableName.Replace("Master", string.Empty)}List]";

            var lines = new List<string>();

            lines.Add("CREATE PROCEDURE " + procedureName + " (");
            lines.Add("    @PageNumber INT = 1");
            lines.Add("    , @PageSize INT = 10");
            lines.Add("    , @SortColumn VARCHAR(50) = ''");
            lines.Add("    , @SortOrder VARCHAR(5) = ''");
            lines.Add("    , @SearchText VARCHAR(5) = ''");
            lines.Add("    )");
            lines.Add("AS");
            lines.Add("BEGIN");
            lines.Add("    SET @SearchText = ISNULL(RTRIM(LTRIM(@SearchText)), '');");
            lines.Add("    SET @SortColumn = ISNULL(NULLIF(@SortColumn, ''), '" + secondColumn + "');");
            lines.Add("    SET @SortOrder = ISNULL(NULLIF(@SortOrder, ''), 'ASC');");
            lines.Add("");

            for (var x = 0; x < columnNames.Count; x++)
            {
                var columnName = columnNames[x];

                if (x > 0)
                    lines.Add("        , t.[" + columnName + "]");
                else
                    lines.Add("    SELECT t.[" + columnName + "]");
            }

            var auditColumns = new List<string>
            {
                "CreatedBy",
                "CreatedOn",
                "CreatedIpAddress",
                "LastModifiedBy",
                "LastModifiedOn",
                "LastModifiedIpAddress",
                "IsActive",
                "IsDeleted",
                "DeletedBy",
                "DeletedOn",
                "DeletedIpAddress",
            };

            foreach (var item in auditColumns)
            {
                if (!columnNames.Any(x => string.Equals(x, item, StringComparison.InvariantCultureIgnoreCase)))
                    lines.Add("        , t.[" + item + "]");
            }

            lines.Add("        , COUNT(CASE ");
            lines.Add("                WHEN ISNULL(t.[IsActive], 1) = 1");
            lines.Add("                    AND ISNULL(t.[IsDeleted], 0) = 0");
            lines.Add("                    THEN 1");
            lines.Add("                ELSE NULL");
            lines.Add("                END) OVER () AS [TotalRecords]");
            lines.Add("    FROM " + fullTableName + " t");
            lines.Add("    WHERE ISNULL(t.[IsActive], 1) = 1");
            lines.Add("        AND ISNULL(t.[IsDeleted], 0) = 0");
            lines.Add("        AND (");
            lines.Add("            @SearchText = ''");
            lines.Add("            OR (");
            lines.Add("                @SearchText <> ''");
            lines.Add("                AND (");

            for (var x = 0; x < columnNames.Count; x++)
            {
                var columnName = columnNames[x];

                if (x > 0)
                    lines.Add("                    OR t.[" + columnName + "] LIKE '%' + @SearchText + '%'");
                else
                    lines.Add("                    t.[" + columnName + "] LIKE '%' + @SearchText + '%'");
            }

            lines.Add("                    )");
            lines.Add("                )");
            lines.Add("            )");

            for (var x = 0; x < columnNames.Count; x++)
            {
                var columnName = columnNames[x];

                if (x > 0)
                    lines.Add("        , (");
                else
                    lines.Add("    ORDER BY (");

                lines.Add("            CASE ");
                lines.Add("                WHEN @SortColumn = '" + columnName + "'");
                lines.Add("                    AND @SortOrder = 'ASC'");
                lines.Add("                    THEN t.[" + columnName + "]");
                lines.Add("                END");
                lines.Add("            ) ASC");
                lines.Add("        , (");
                lines.Add("            CASE ");
                lines.Add("                WHEN @SortColumn = '" + columnName + "'");
                lines.Add("                    AND @SortOrder = 'DESC'");
                lines.Add("                    THEN t.[" + columnName + "]");
                lines.Add("                END");

                var lastLine = "            ) DESC";

                if (x == columnNames.Count - 1)
                    lastLine = lastLine + " OFFSET @PageSize * (@PageNumber - 1) ROWS";

                lines.Add(lastLine);
            }

            lines.Add("");
            lines.Add("    FETCH NEXT @PageSize ROWS ONLY;");
            lines.Add("END");

            return string.Join(Environment.NewLine, lines);
        }

        private static string GetSaveProcedure(string tableSchema, string tableName, string spPrefix, List<string> columnNames)
        {
            if (columnNames.Count < 2)
                return string.Empty;

            var firstColumn = columnNames[0];
            var secondColumn = columnNames[1];

            var fullTableName = $"[{tableSchema}].[{tableName}]";
            var procedureName = $"[dbo].[usp_{spPrefix}Save{tableName.Replace("Master", string.Empty)}]";
            var title = GetTitle(tableName.Replace("Master", string.Empty));

            var lines = new List<string>
            {
                "CREATE PROCEDURE " + procedureName + " (",
                "    @" + firstColumn + " INT = 0",
                "    , @" + secondColumn + " NVARCHAR(MAX) = ''",
                "    , @UserId INT = 0",
                "    , @IpAddress NVARCHAR(500) = ''",
                "    , @Action NVARCHAR(5) = 'A'",
                "    )",
                "AS",
                "BEGIN",
                "    -- Validating actions",
                "    IF @Action NOT IN (",
                "            'A'",
                "            , 'U'",
                "            , 'D'",
                "            )",
                "    BEGIN",
                "        SELECT CAST(0 AS BIT) [IsSuccess]",
                "            , 'Invalid operation requested.' [Message]",
                "            , 500 [StatusCode]",
                "            , - 1 [Data]",
                "",
                "        RETURN;",
                "    END",
                "",
                "    -- In add mode ignoring primary key value",
                "    SELECT @" + firstColumn + " = CASE ",
                "            WHEN @Action = 'A'",
                "                THEN 0",
                "            ELSE ISNULL(@" + firstColumn + ", 0)",
                "            END;",
                "",
                "    SELECT @" + secondColumn + " = LTRIM(RTRIM(ISNULL(@" + secondColumn + ", '')));",
                "",
                "    -- In Add/Update mode validating inputs",
                "    IF @Action IN (",
                "            'A'",
                "            , 'U'",
                "            )",
                "        AND @" + secondColumn + " = ''",
                "    BEGIN",
                "        SELECT CAST(0 AS BIT) [IsSuccess]",
                "            , '" + title + " should not be empty.' [Message]",
                "            , 500 [StatusCode]",
                "            , - 1 [Data]",
                "",
                "        RETURN;",
                "    END",
                "",
                "    -- In Add/Update mode validating duplicacy",
                "    IF @Action IN (",
                "            'A'",
                "            , 'U'",
                "            )",
                "        AND EXISTS (",
                "            SELECT TOP 1 1",
                "            FROM " + fullTableName + " t",
                "            WHERE t.[" + secondColumn + "] = @" + secondColumn + "",
                "                AND t.[" + firstColumn + "] <> @" + firstColumn + "",
                "                AND t.[IsActive] = 1",
                "                AND t.[IsDeleted] = 0",
                "            )",
                "    BEGIN",
                "        SELECT CAST(0 AS BIT) [IsSuccess]",
                "            , '" + title + " already exists.' [Message]",
                "            , 500 [StatusCode]",
                "            , - 1 [Data]",
                "",
                "        RETURN;",
                "    END",
                "",
                "    -- In Update/Delete mode checking existance of records",
                "    IF @Action IN (",
                "            'U'",
                "            , 'D'",
                "            )",
                "        AND NOT EXISTS (",
                "            SELECT TOP 1 1",
                "            FROM " + fullTableName + " t",
                "            WHERE t.[" + firstColumn + "] = @" + firstColumn + "",
                "                AND t.[IsActive] = 1",
                "                AND t.[IsDeleted] = 0",
                "            )",
                "    BEGIN",
                "        SELECT CAST(0 AS BIT) [IsSuccess]",
                "            , '" + title + " does not exists.' [Message]",
                "            , 500 [StatusCode]",
                "            , - 1 [Data]",
                "",
                "        RETURN;",
                "    END",
                "",
                "    IF @Action = 'A'",
                "    BEGIN",
                "        INSERT INTO " + fullTableName + " (",
                "            [" + secondColumn + "]",
                "            , [CreatedBy]",
                "            , [CreatedOn]",
                "            , [CreatedIpAddress]",
                "            , [IsActive]",
                "            , [IsDeleted]",
                "            )",
                "        SELECT @" + secondColumn + " [" + secondColumn + "]",
                "            , @UserId [CreatedBy]",
                "            , GETUTCDATE() [CreatedOn]",
                "            , @IpAddress [CreatedIpAddress]",
                "            , 1 [IsActive]",
                "            , 0 [IsDeleted];",
                "",
                "        SELECT @" + firstColumn + " = SCOPE_IDENTITY();",
                "",
                "        SELECT CAST(1 AS BIT) [IsSuccess]",
                "            , '" + title + " saved successfully.' [Message]",
                "            , 200 [StatusCode]",
                "            , @" + firstColumn + " [Data];",
                "    END",
                "",
                "    IF @Action = 'U'",
                "    BEGIN",
                "        UPDATE t",
                "        SET t.[" + secondColumn + "] = @" + secondColumn + "",
                "            , t.[LastModifiedBy] = @UserId",
                "            , t.[LastModifiedOn] = GETUTCDATE()",
                "            , t.[LastModifiedIpAddress] = @IpAddress",
                "        FROM " + fullTableName + " t",
                "        WHERE t.[IsActive] = 1",
                "            AND t.[IsDeleted] = 0",
                "            AND t.[" + firstColumn + "] = @" + firstColumn + ";",
                "",
                "        SELECT CAST(1 AS BIT) [IsSuccess]",
                "            , '" + title + " updated successfully.' [Message]",
                "            , 200 [StatusCode]",
                "            , @" + firstColumn + " [Data];",
                "    END",
                "",
                "    IF @Action = 'D'",
                "    BEGIN",
                "        UPDATE t",
                "        SET t.[IsActive] = 0",
                "            , t.[IsDeleted] = 1",
                "            , t.[DeletedBy] = @UserId",
                "            , t.[DeletedOn] = GETUTCDATE()",
                "            , t.[DeletedIpAddress] = @IpAddress",
                "        FROM " + fullTableName + " t",
                "        WHERE t.[IsActive] = 1",
                "            AND t.[IsDeleted] = 0",
                "            AND t.[" + firstColumn + "] = @" + firstColumn + ";",
                "",
                "        SELECT CAST(1 AS BIT) [IsSuccess]",
                "            , '" + title + " deleted successfully.' [Message]",
                "            , 200 [StatusCode]",
                "            , @" + firstColumn + " [Data];",
                "    END",
                "END",
            };

            return string.Join(Environment.NewLine, lines);
        }

        private static string GetSaveProcedureMoreThanTwoColumns(string tableSchema, string tableName, string spPrefix, List<FormFieldDto> formFields)
        {
            if (formFields.Count < 3)
                return string.Empty;

            var dataMaps = new List<(string dataType, string value)>
            {
                ("bigint", "0"),
                ("bit", "0"),
                ("datetime", "null"),
                ("datetime2", "null"),
                ("decimal", "0"),
                ("float", "0"),
                ("int", "0"),
                ("nvarchar", "''"),
                ("time", "null"),
                ("uniqueidentifier", "null"),
                ("varchar", "''"),
            };

            var firstColumn = formFields[0].COLUMN_NAME;
            var fullTableName = $"[{tableSchema}].[{tableName}]";
            var procedureName = $"[dbo].[usp_{spPrefix}Save{tableName.Replace("Master", string.Empty)}]";
            var title = GetTitle(tableName.Replace("Master", string.Empty));

            var lines = new List<string>();

            lines.Add("CREATE PROCEDURE " + procedureName + " (");

            for (int x = 0; x < formFields.Count; x++)
            {
                var columnName = formFields[x].COLUMN_NAME;
                var dataType = formFields[x].DATA_TYPE;
                var isString = dataType.ToLower().Contains("char");
                var value = "null";

                if (dataMaps.Any(x => string.Equals(x.dataType, dataType, StringComparison.InvariantCultureIgnoreCase)))
                    value = dataMaps.FirstOrDefault(x => string.Equals(x.dataType, dataType, StringComparison.InvariantCultureIgnoreCase)).value;

                if (x > 0)
                    lines.Add("    , @" + columnName + " " + dataType + (isString ? "(MAX)" : string.Empty) + " = " + value);
                else
                    lines.Add("    @" + columnName + " " + dataType + (isString ? "(MAX)" : string.Empty) + " = " + value);
            }

            lines.Add("    , @UserId INT = 0");
            lines.Add("    , @IpAddress NVARCHAR(500) = ''");
            lines.Add("    , @Action NVARCHAR(5) = 'A'");
            lines.Add("    )");
            lines.Add("AS");
            lines.Add("BEGIN");
            lines.Add("    -- Validating actions");
            lines.Add("    IF @Action NOT IN (");
            lines.Add("            'A'");
            lines.Add("            , 'U'");
            lines.Add("            , 'D'");
            lines.Add("            )");
            lines.Add("    BEGIN");
            lines.Add("        SELECT CAST(0 AS BIT) [IsSuccess]");
            lines.Add("            , 'Invalid operation requested.' [Message]");
            lines.Add("            , 500 [StatusCode]");
            lines.Add("            , - 1 [Data]");
            lines.Add("");
            lines.Add("        RETURN;");
            lines.Add("    END");
            lines.Add("");
            lines.Add("    -- In add mode ignoring primary key value");
            lines.Add("    SELECT @" + firstColumn + " = CASE ");
            lines.Add("            WHEN @Action = 'A'");
            lines.Add("                THEN 0");
            lines.Add("            ELSE ISNULL(@" + firstColumn + ", 0)");
            lines.Add("            END;");
            lines.Add("");
            lines.Add("    -- In Update/Delete mode checking existance of records");
            lines.Add("    IF @Action IN (");
            lines.Add("            'U'");
            lines.Add("            , 'D'");
            lines.Add("            )");
            lines.Add("        AND NOT EXISTS (");
            lines.Add("            SELECT TOP 1 1");
            lines.Add("            FROM " + fullTableName + " t");
            lines.Add("            WHERE t.[" + firstColumn + "] = @" + firstColumn + "");
            lines.Add("                AND t.[IsActive] = 1");
            lines.Add("                AND t.[IsDeleted] = 0");
            lines.Add("            )");
            lines.Add("    BEGIN");
            lines.Add("        SELECT CAST(0 AS BIT) [IsSuccess]");
            lines.Add("            , '" + title + " does not exists.' [Message]");
            lines.Add("            , 500 [StatusCode]");
            lines.Add("            , - 1 [Data]");
            lines.Add("");
            lines.Add("        RETURN;");
            lines.Add("    END");
            lines.Add("");
            lines.Add("    IF @Action = 'A'");
            lines.Add("    BEGIN");
            lines.Add("        INSERT INTO " + fullTableName + " (");

            for (int x = 1; x < formFields.Count; x++)
            {
                var columnName = formFields[x].COLUMN_NAME;

                if (x > 1)
                    lines.Add("            , [" + columnName + "]");
                else
                    lines.Add("            [" + columnName + "]");
            }

            lines.Add("            , [CreatedBy]");
            lines.Add("            , [CreatedOn]");
            lines.Add("            , [CreatedIpAddress]");
            lines.Add("            , [IsActive]");
            lines.Add("            , [IsDeleted]");
            lines.Add("            )");

            for (int x = 1; x < formFields.Count; x++)
            {
                var columnName = formFields[x].COLUMN_NAME;

                if (x > 1)
                    lines.Add("            , @" + columnName + " [" + columnName + "]");
                else
                    lines.Add("        SELECT @" + columnName + " [" + columnName + "]");
            }

            lines.Add("            , @UserId [CreatedBy]");
            lines.Add("            , GETUTCDATE() [CreatedOn]");
            lines.Add("            , @IpAddress [CreatedIpAddress]");
            lines.Add("            , 1 [IsActive]");
            lines.Add("            , 0 [IsDeleted];");
            lines.Add("");
            lines.Add("        SELECT @" + firstColumn + " = SCOPE_IDENTITY();");
            lines.Add("");
            lines.Add("        SELECT CAST(1 AS BIT) [IsSuccess]");
            lines.Add("            , '" + title + " saved successfully.' [Message]");
            lines.Add("            , 200 [StatusCode]");
            lines.Add("            , @" + firstColumn + " [Data];");
            lines.Add("    END");
            lines.Add("");
            lines.Add("    IF @Action = 'U'");
            lines.Add("    BEGIN");
            lines.Add("        UPDATE t");

            for (int x = 1; x < formFields.Count; x++)
            {
                var columnName = formFields[x].COLUMN_NAME;

                if (x > 1)
                    lines.Add("            , t.[" + columnName + "] = @" + columnName);
                else
                    lines.Add("        SET t.[" + columnName + "] = @" + columnName);
            }

            lines.Add("            , t.[LastModifiedBy] = @UserId");
            lines.Add("            , t.[LastModifiedOn] = GETUTCDATE()");
            lines.Add("            , t.[LastModifiedIpAddress] = @IpAddress");
            lines.Add("        FROM " + fullTableName + " t");
            lines.Add("        WHERE t.[IsActive] = 1");
            lines.Add("            AND t.[IsDeleted] = 0");
            lines.Add("            AND t.[" + firstColumn + "] = @" + firstColumn + ";");
            lines.Add("");
            lines.Add("        SELECT CAST(1 AS BIT) [IsSuccess]");
            lines.Add("            , '" + title + " updated successfully.' [Message]");
            lines.Add("            , 200 [StatusCode]");
            lines.Add("            , @" + firstColumn + " [Data];");
            lines.Add("    END");
            lines.Add("");
            lines.Add("    IF @Action = 'D'");
            lines.Add("    BEGIN");
            lines.Add("        UPDATE t");
            lines.Add("        SET t.[IsActive] = 0");
            lines.Add("            , t.[IsDeleted] = 1");
            lines.Add("            , t.[DeletedBy] = @UserId");
            lines.Add("            , t.[DeletedOn] = GETUTCDATE()");
            lines.Add("            , t.[DeletedIpAddress] = @IpAddress");
            lines.Add("        FROM " + fullTableName + " t");
            lines.Add("        WHERE t.[IsActive] = 1");
            lines.Add("            AND t.[IsDeleted] = 0");
            lines.Add("            AND t.[" + firstColumn + "] = @" + firstColumn + ";");
            lines.Add("");
            lines.Add("        SELECT CAST(1 AS BIT) [IsSuccess]");
            lines.Add("            , '" + title + " deleted successfully.' [Message]");
            lines.Add("            , 200 [StatusCode]");
            lines.Add("            , @" + firstColumn + " [Data];");
            lines.Add("    END");
            lines.Add("END");

            return string.Join(Environment.NewLine, lines);
        }

        private static string GetColumnType(string DATA_TYPE, string IS_NULLABLE)
        {
            var isNullable = !string.Equals(IS_NULLABLE, "NO", StringComparison.InvariantCultureIgnoreCase);
            var dataType = (DATA_TYPE ?? string.Empty).ToLowerInvariant();
            var frameworkType = GetFrameworkType(dataType);

            if (!string.IsNullOrEmpty(frameworkType)
                && !string.Equals(frameworkType, "string", StringComparison.InvariantCultureIgnoreCase))
                if (isNullable)
                    frameworkType = $"{frameworkType}?";

            return frameworkType;
        }

        private static string GetFrameworkType(string dataType)
        {
            var frameworkType = string.Empty;

            // https://docs.microsoft.com/en-us/dotnet/framework/data/adonet/sql-server-data-type-mappings?redirectedfrom=MSDN
            switch (dataType)
            {
                case "bigint":
                    frameworkType = "long";
                    break;

                case "binary":
                case "image":
                case "rowversion":
                case "timestamp":
                case "tinyint":
                case "varbinary":
                    frameworkType = "byte";
                    break;

                case "bit":
                    frameworkType = "bool";
                    break;

                case "char":
                case "nchar":
                case "ntext":
                case "nvarchar":
                case "text":
                case "varchar":
                    frameworkType = "string";
                    break;

                case "date":
                case "datetime":
                case "datetime2":
                case "smalldatetime":
                    frameworkType = "DateTime";
                    break;

                case "datetimeoffset":
                    frameworkType = "DateTimeOffset";
                    break;

                case "decimal":
                case "money":
                case "numeric":
                case "smallmoney":
                    frameworkType = "decimal";
                    break;

                case "float":
                    frameworkType = "double";
                    break;

                case "int":
                    frameworkType = "int";
                    break;

                case "real":
                    frameworkType = "Single";
                    break;

                case "smallint":
                    frameworkType = "short";
                    break;

                case "sql_variant":
                    frameworkType = "object";
                    break;

                case "time":
                    frameworkType = "TimeSpan";
                    break;

                case "uniqueidentifier":
                    frameworkType = "Guid";
                    break;

                case "xml":
                    frameworkType = "Xml";
                    break;
            }

            return frameworkType;
        }
    }
}
