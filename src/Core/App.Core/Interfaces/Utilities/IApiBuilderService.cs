using App.Common.Models;
using System.Collections.Generic;

namespace App.Core.Interfaces.Utilities
{
    public interface IApiBuilderService
    {
        AppResponse<List<string>> GetMasterResources(string tableSchema, string tableName, string moduleName, string spPrefix);
        AppResponse<List<string>> GetOrgResources(string tableSchema, string tableName, string moduleName, string spPrefix);
        AppResponse<List<string>> GetMasterProcedures(string tableSchema, string tableName, string spPrefix);
        AppResponse<List<string>> GetOrgProcedures(string tableSchema, string tableName, string spPrefix);
    }
}
