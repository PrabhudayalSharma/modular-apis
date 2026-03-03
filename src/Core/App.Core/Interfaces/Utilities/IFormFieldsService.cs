using App.Common.Models;
using App.Core.Models.Utilities;
using System.Collections.Generic;

namespace App.Core.Interfaces.Utilities
{
    public interface IFormFieldsService
    {
        AppResponse<List<string>> GetMasterFormFields(string tableSchema, string tableName);
        AppResponse<List<string>> GetOrgFormFields(string tableSchema, string tableName);
        string GenerateMasterUIComponents(FormFieldRequestDto request);
        string GenerateOrgUIComponents(FormFieldRequestDto request);
    }
}
