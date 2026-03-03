using System;

namespace App.Core.Models.Agency.AuditLog
{
    public class AuditLogDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Name { get; set; }
        public string RoleName { get; set; }
        public string Email { get; set; }
        public int AuditLogsId { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string Action { get; set; }
        public string ScreenName { get; set; }
        public DateTime LogDate { get; set; }
        public string ColumnName { get; set; }
        public string TableName { get; set; }
        public string LastLoggedinTime { get; set; }
        public string LastLoggedoutTime { get; set; }
        public string IPAddress { get; set; }
        public int OrganizationID { get; set; }
        public int UserId { get; set; }
        public bool isLoggedin { get; set; }
        public string UserTimeZone { get; set; }
        public int TotalRecords { get; set; }
    }
    public class LoginLogDto
    {
        public int Id { get; set; }
        public int? LoginUserId { get; set; }
        public string? LoginUserName { get; set; }
        public string LoginStatus { get; set; }
        public string LoginTime { get; set; }
        public string LogoutTime { get; set; }
        public DateTime CreatedOn { get; set; }
        public int TotalRecords { get; set; }
    }

}