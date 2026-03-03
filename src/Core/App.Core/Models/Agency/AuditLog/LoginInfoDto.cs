using System;

namespace App.Core.Models.Agency.AuditLog
{
    public class LoginInfoDto
    {
        public int Id { get; set; }
        public string LoginUserId { get; set; }
        public string LoginUserName { get; set; }
        public string LoginUserIP { get; set; }
        public DateTime? LoginTime { get; set; }
        public string LoginStatus { get; set; }
        public int LoginAccessFailedCount { get; set; }
        public bool IsUserLocked { get; set; }
        public string DeviceId { get; set; }
        public DateTime? LogoutTime { get; set; }
        public int TotalRecords { get; set; }
    }
}
