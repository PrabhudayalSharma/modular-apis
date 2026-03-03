using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientInsuranceAndSubscriberInfoLog", Schema = "pat")]
    public class ClientInsuranceAndSubscriberInfoLog : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long LogId { get; set; }

        [Required]
        public int ClientInsuranceAndSubscriberInfoId { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        public string InsuranceCompanyName { get; set; } = string.Empty;

        [Required]
        public string InsuranceCompanyAddress { get; set; } = string.Empty;
        public DateTime? InsuranceIssueDate { get; set; }

        [Required]
        public string InsuranceGroupName { get; set; } = string.Empty;

        [Required]
        public string InsurancePlanName { get; set; } = string.Empty;

        [Required]
        public string InsuranceIdNumber { get; set; } = string.Empty;

        [Required]
        public string PrimaryInsuranceNotes { get; set; } = string.Empty;
        public bool? IsClientAndInsuredPersonSame { get; set; }
        public int? InsuredPersonDetailsInsuredPersonId { get; set; }

        [Required]
        public string InsuranceFrontImageUrl { get; set; } = string.Empty;

        [Required]
        public string InsuranceBackImageUrl { get; set; } = string.Empty;
        public int? ClientInsurancesInfoClientInsurancesInfoId { get; set; }
        public DateTime? InsuranceEndDate { get; set; }

        [Required]
        public string InsuranceID { get; set; } = string.Empty;

        [Required]
        public int InsuranceTypeId { get; set; }

        [Required]
        public string Coinsurance { get; set; } = string.Empty;

        [Required]
        public string Copay { get; set; } = string.Empty;

        [Required]
        public bool Deductible { get; set; }

        [Required]
        public int InsuranceCompanyId { get; set; }
        public bool? ShowInsuredPerson { get; set; }
        public int? VersionId { get; set; }

        [MaxLength(100)]
        public string Guid { get; set; }
    }
}
