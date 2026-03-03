namespace App.Core.Models.Utilities
{
    public class ApiBuildRequestDto
    {
        public string TableSchema { get; set; }
        public string TableName { get; set; }
        public string ModuleName { get; set; }
        public string SpPrefix { get; set; }
    }
}
