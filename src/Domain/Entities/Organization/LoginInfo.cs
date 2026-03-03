using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("LoginInfo", Schema = "org")]
    public class LoginInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string LoginUserId { get; set; }
        public string LoginUserName { get; set; }
        public string LoginUserIP { get; set; }
        public DateTime? LoginTime { get; set; }
        public string LoginStatus { get; set; }

        [Required]
        public int LoginAccessFailedCount { get; set; }

        [Required]
        public bool IsUserLocked { get; set; }
        public string DeviceId { get; set; }
        public DateTime? LogoutTime { get; set; }
    }
}
