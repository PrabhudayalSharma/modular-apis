using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("OrgMemberEducationAndCred", Schema = "org")]
    public class OrgMemberEducationAndCred : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrgMemberEducationAndCredId { get; set; }

        [ForeignKey("OrgMemberInfo_OrgMemberId")]
        [Required]
        public int OrgMemberId { get; set; }

        [MaxLength(50)]
        [Required]
        public string Degree { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string Credentials { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string CAQHid { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string NPI { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string StateLicense { get; set; } = string.Empty;
        public DateTime? SLExpirationDate { get; set; }

        [MaxLength(50)]
        [Required]
        public string DEA { get; set; } = string.Empty;
        public DateTime? DEAExpirationDate { get; set; }

        [MaxLength(50)]
        [Required]
        public string CDS { get; set; } = string.Empty;
        public DateTime? CDSEXpirationDate { get; set; }

        [MaxLength(50)]
        [Required]
        public string BoardAffiliationName { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string BoardID { get; set; } = string.Empty;
        public DateTime? BoardExpirationDate { get; set; }

        [MaxLength(50)]
        public string BoardAffiliationName2 { get; set; }
        public DateTime? BoardExpirationDate2 { get; set; }

        [MaxLength(50)]
        public string BoardID2 { get; set; }
        public DateTime? SLExpirationDate2 { get; set; }

        [MaxLength(50)]
        public string StateLicense2 { get; set; }
        public int? StateLicenseStateId { get; set; }
        public int? StateLicenseStateId2 { get; set; }

        public OrgMemberInfo OrgMemberInfo_OrgMemberId { get; set; }
    }
}
