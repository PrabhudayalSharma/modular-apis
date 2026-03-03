using Domain.Common;
using Domain.Entities.Organization;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Communication
{
    [Table("ChatConnectedUser", Schema = "cms")]
    public class ChatConnectedUser : AuditableEntity
    {

        [Required]
        public int Id { get; set; }
        public string ConnectionId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        [ForeignKey("User_UserId")]
        [Required]
        public int UserId { get; set; }
        public DateTime? DeletedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public string DeviceId { get; set; }

        public User User_UserId { get; set; }
    }
}
