using System.Collections.Generic;

namespace App.Core.Models.Utilities
{
    public class FormFieldRequestDto
    {
        public List<TableAndSchemaDto> Tables { get; set; }
        public string BaseDirectoryPath { get; set; }
    }
}
