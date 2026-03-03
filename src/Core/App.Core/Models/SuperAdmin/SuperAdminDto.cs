namespace App.Core.Models.SuperAdmin
{
    public class SuperAdminDto
    {
        public int SuperAdminLoginId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int? RoleId { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public bool IsBlock { get; set; } = false;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public string Action { get; set; }
        public bool? IsDatabaseAccess { get; set; }
        public bool? IsConfigurationsAccess { get; set; }
        public bool? IsUsersAccess { get; set; }
        public bool? IsOrganizationAccess { get; set; }
        public bool? IsOrganizationRequestAccess { get; set; }
        public bool? IsSupportAccess { get; set; }
        public bool? IsAuditLogsAccess { get; set; }
        public bool? IsLoginLogsAccess { get; set; }
        public bool? IsFaqListAccess { get; set; }
    }
}
