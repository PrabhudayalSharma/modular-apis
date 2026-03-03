using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.SuperAdmin
{
    [Table("OrganizationsDetail", Schema = "dbo")]
    public class OrganizationsDetail : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrganizationsDetailId { get; set; }

        [ForeignKey("Organizations_OrganizationId")]
        [Required]
        public int OrganizationId { get; set; }

        [MaxLength(100)]
        [Required]
        public string OrganizationName { get; set; } = string.Empty;

        [MaxLength(1000)]
        [Required]
        public string OrganizationDetails { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        [Required]
        public string MobileNo { get; set; } = string.Empty;

        [MaxLength(400)]
        [Required]
        public string Address { get; set; } = string.Empty;

        [MaxLength(200)]
        public string ImagePath { get; set; }

        [MaxLength(100)]
        [Required]
        public string ContactPersonFirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string ContactPersonMiddleName { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string ContactPersonLastName { get; set; } = string.Empty;

        [MaxLength(100)]
        //[Required]
        public string ContactPersonEmail { get; set; } = string.Empty;

        [MaxLength(20)]
        //[Required]
        public string ContactPersonMobileNo { get; set; } = string.Empty;
        public int? CountryId { get; set; }
        public int? StateId { get; set; }

        [MaxLength(100)]
        public string City { get; set; }
        public int? DatabaseDetailId { get; set; }
        public int? ContactPersonSuffix { get; set; }

        [Required]
        public int OrganizationTypeId { get; set; }

        [Required]
        public string OrganizationAccountNumber { get; set; } = string.Empty;

        [Required]
        public bool VIP { get; set; }
        public int? ZipCode { get; set; }
        public int? ZipExtension { get; set; }
        public string OpeningTime { get; set; }

        [MaxLength(100)]
        public string Businessname { get; set; }

        public Organizations Organizations_OrganizationId { get; set; }
    }
}
