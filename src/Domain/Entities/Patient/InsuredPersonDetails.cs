using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("InsuredPersonDetails", Schema = "pat")]
    public class InsuredPersonDetails : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int InsuredPersonId { get; set; }

        [Required]
        public int ClientId { get; set; }
        public string InsuredPersonFirstName { get; set; }
        public string InsuredPersonLastName { get; set; }
        public string InsuredPersonMiddleName { get; set; }
        public int? InsuredPersonGenderId { get; set; }
        public DateTime? InsuredPersonBirthDate { get; set; }

        [Required]
        public string InsuredPersonPhone { get; set; } = string.Empty;
        public int? RelationshipId { get; set; }

        [Required]
        public string InsuredPersonAddress { get; set; } = string.Empty;

        [Required]
        public string InsuredPersonApartmentOrUnit { get; set; } = string.Empty;
        public int? CountryId { get; set; }
        public int? StateId { get; set; }

        [Required]
        public string ZipCode { get; set; } = string.Empty;

        [Required]
        public string CityName { get; set; } = string.Empty;
        public int? SuffixId { get; set; }

        [Required]
        public int ClientInsuranceAndSubscriberInfoId { get; set; }
        public int? VersionId { get; set; }

        [MaxLength(100)]
        public string Guid { get; set; }
    }
}
