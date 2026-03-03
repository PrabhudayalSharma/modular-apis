using Domain.Common;
using Domain.Entities.Master;
using Domain.Entities.Organization;
using Domain.Entities.Patient;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("PatientEncounter", Schema = "clm")]
    public class PatientEncounter : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PatientEncounterId { get; set; }

        [ForeignKey("ClientInfo_PatientID")]
        [Required]
        public int PatientID { get; set; }

        [ForeignKey("ClientAppointments_PatientAppointmentId")]
        [Required]
        public int PatientAppointmentId { get; set; }

        [Required]
        public DateTime DateOfService { get; set; }

        [Required]
        public DateTime StartDateTime { get; set; }

        [Required]
        public DateTime EndDateTime { get; set; }

        [ForeignKey("OrgMemberInfo_StaffID")]
        [Required]
        public int StaffID { get; set; }

        [Required]
        public string NonBillableNotes { get; set; } = string.Empty;
        public bool? IsBillableEncounter { get; set; }

        [ForeignKey("ClientContactInfo_OfficeAddressID")]
        public int? OfficeAddressID { get; set; }
        public int? ServiceLocationID { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;
        public int? NotetypeId { get; set; }

        [Required]
        public int OrganizationID { get; set; }

        [Required]
        public string CustomAddress { get; set; } = string.Empty;
        public int? CustomAddressID { get; set; }

        [ForeignKey("MasterAppointmentType_AppointmentTypeId")]
        [Required]
        public int AppointmentTypeId { get; set; }

        [Required]
        public int MasterPatientLocationId { get; set; }

        public MasterAppointmentType MasterAppointmentType_AppointmentTypeId { get; set; }
        public ClientContactInfo ClientContactInfo_OfficeAddressID { get; set; }
        public ClientAppointments ClientAppointments_PatientAppointmentId { get; set; }
        public ClientInfo ClientInfo_PatientID { get; set; }
        public OrgMemberInfo OrgMemberInfo_StaffID { get; set; }
    }
}
