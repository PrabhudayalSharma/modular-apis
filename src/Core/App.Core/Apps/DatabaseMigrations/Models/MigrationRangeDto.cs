namespace App.Core.Apps.DatabaseMigrations.Models
{
    public sealed class MigrationRangeDto
    {
        public string FromMigration { get; set; }
        public string ToMigration { get; set; }
    }
}
