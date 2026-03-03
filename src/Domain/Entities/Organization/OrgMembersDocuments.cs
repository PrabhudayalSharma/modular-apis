using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("OrgMembersDocuments", Schema = "org")]
    public class OrgMembersDocuments : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrgMemberDocId { get; set; }

        [Required]
        public int OrgMemberUserId { get; set; }
        public int? DocumentTypeId { get; set; }

        [MaxLength(50)]
        public string DocumentTypeName { get; set; }
        public DateTime? DocumentExpirationDate { get; set; }

        [MaxLength(50)]
        [Required]
        public string DocumentTitle { get; set; } = string.Empty;

        [MaxLength(500)]
        public string DocumentFrontImageUrl { get; set; }
    }
}
