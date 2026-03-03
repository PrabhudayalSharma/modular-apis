using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientRequest", Schema = "pat")]
    public class ClientRequest : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClientRequestId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string PreferredName { get; set; }
        public int? Suffix { get; set; }
        public int? GenderId { get; set; }
        public string DateOfBirth { get; set; }
        public string SSN { get; set; }
        public string CountryName { get; set; }
        public string StreetAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public int? CountryId { get; set; }
        public int? StateId { get; set; }
        public string Zip { get; set; }
        public string MobileNo { get; set; }

        [MaxLength(255)]
        public string Reason { get; set; }
        public string PersonalEmail { get; set; }
        public string InsuranceCompany { get; set; }
        public string InsuranceID { get; set; }
        public string GroupNumber { get; set; }
        public string PolicyholderFName { get; set; }
        public string PolicyholderLName { get; set; }
        public string PhDateOfBirth { get; set; }

        [MaxLength(20)]
        public string Status { get; set; }
        public int? OrganizationId { get; set; }
        public int? ClientId { get; set; }

        [MaxLength(200)]
        public string Guid { get; set; }
    }
}
