namespace App.Core.Models.SuperAdmin
{
    public class DatabaseDto
    {
        public int DatabaseDetailId { get; set; }
        public string ServerName { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConnectionString { get; set; } = string.Empty;
        public bool IsCentralised { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public string Action { get; set; }
    }
}
