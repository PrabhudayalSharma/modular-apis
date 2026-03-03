using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ReleaseOfInformationInfo", Schema = "pat")]
    public class ReleaseOfInformationInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReleaseOfInformationId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        public int? ClientId { get; set; }

        [Required]
        public int OrganizationId { get; set; }
        public int? ProviderId { get; set; }
        public int? RelationshipId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public bool? IsAuthorize { get; set; }
        public string Purpose { get; set; }
        public bool? IsHealthInformation { get; set; }
        public bool? IsRecords { get; set; }
        public string HealthRecords { get; set; }
        public bool? IsDateOfAuthorization { get; set; }
        public DateTime? DateOfAuthorization { get; set; }
        public bool? IsLLCFulfills { get; set; }
        public bool? IsEventOccurs { get; set; }
        public string Event { get; set; }
        public string PatientSignature { get; set; }
        public string WitnessSignature { get; set; }
        public DateTime? Date { get; set; }

        [Required]
        public bool IsComplete { get; set; }
        public string Notes { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
