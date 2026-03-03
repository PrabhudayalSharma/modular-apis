using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.SuperAdmin
{
    [Table("OrganizationRequest", Schema = "dbo")]
    public class OrganizationRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RequestID { get; set; }

        [MaxLength(100)]
        public string OrganizationName { get; set; }

        [MaxLength(200)]
        public string Address1 { get; set; }

        [MaxLength(200)]
        public string Address2 { get; set; }

        [MaxLength(20)]
        public string ApartmentNumber { get; set; }

        [MaxLength(100)]
        public string City { get; set; }
        public int? CountryID { get; set; }
        public int? StateID { get; set; }

        [MaxLength(20)]
        public string Zip { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        [MaxLength(250)]
        public string Email { get; set; }
        public string Favicon { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [MaxLength(40)]
        public string Fax { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        public bool IsDeleted { get; set; }
        public string Logo { get; set; }

        [MaxLength(50)]
        public string ContactPersonFirstName { get; set; }

        [MaxLength(50)]
        public string ContactPersonLastName { get; set; }

        [MaxLength(50)]
        public string ContactPersonMiddleName { get; set; }

        [MaxLength(15)]
        public string ContactPersonPhoneNumber { get; set; }

        [MaxLength(20)]
        public string RequestType { get; set; }
        public int? OrganizationId { get; set; }
        public int? PlanId { get; set; }
        public int? ClientCount { get; set; }

        [MaxLength(20)]
        public string Status { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        [Required]
        public int CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }

        [Required]
        public DateTime CreatedOn { get; set; }
        public string CreatedIpAddress { get; set; }
        public string DeletedIpAddress { get; set; }
        public DateTime? DeletedOn { get; set; }
        public int? LastModifiedBy { get; set; }
        public string LastModifiedIpAddress { get; set; }
        public DateTime? LastModifiedOn { get; set; }

        [MaxLength(3)]
        public string UserTimeZone { get; set; }
    }
}
