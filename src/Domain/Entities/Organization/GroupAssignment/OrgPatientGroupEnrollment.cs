using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization.GroupAssignment
{
    [Table("OrgPatientGroupEnrollment", Schema = "org")]
    public class OrgPatientGroupEnrollment : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PatientGroupEnrollmentId { get; set; }
        public int GroupAssignmentId { get; set; }
        public int ClientId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
