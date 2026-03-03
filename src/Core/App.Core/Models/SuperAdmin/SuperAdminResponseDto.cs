using System;

namespace App.Core.Models.SuperAdmin
{
    public class SuperAdminResponseDto
    {
        public int SuperAdminLoginId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int? RoleId { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public bool IsBlock { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public int total_record { get; set; }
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
