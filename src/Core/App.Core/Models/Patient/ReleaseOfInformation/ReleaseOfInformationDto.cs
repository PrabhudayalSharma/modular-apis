using System;

namespace App.Core.Models.Patient.ReleaseOfInformation
{
    public class ReleaseOfInformationDto
    {
        public int ReleaseOfInformationId { get; set; }
        public int ClientId { get; set; }
        public int? RelationshipId { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string? Email { get; set; }
        public bool? IsAuthorize { get; set; } = false;
        public string? Purpose { get; set; }
        public bool? IsHealthInformation { get; set; } = false;
        public bool? IsRecords { get; set; } = false;
        public string? HealthRecords { get; set; }
        public bool? IsDateOfAuthorization { get; set; } = false;
        public DateTime? DateOfAuthorization { get; set; }
        public bool? IsLLCFulfills { get; set; } = false;
        public bool? IsEventOccurs { get; set; } = false;
        public string? Event { get; set; }
        public string? PatientSignature { get; set; }
        public string? WitnessSignature { get; set; }
        public DateTime? Date { get; set; }
        public bool IsComplete { get; set; } = false;
    }
}
