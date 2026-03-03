using App.Core.Models.Agency.ClientDetails;
using System.Collections.Generic;

namespace App.Core.Models.Patient.Consents
{
    public class PatientConsentDetailsDto
    {
        public int OrganizationId { get; set; }
        public int? ClientId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleInitial { get; set; }
        public string? LastName { get; set; }
        public string? DOB { get; set; }
        public string ImageUrl { get; set; }
        public int GenderAssignedId { get; set; }
        public string MRN { get; set; }
        public string PreferredName { get; set; }
        public int IsActive { get; set; }
        public int IsLock { get; set; }
        public List<GuardianDetailsDto>? GuardianDetailsDto { get; set; }
        public List<ClientsContactInfoDto>? ClientsContactInfoDto { get; set; }
    }
}
