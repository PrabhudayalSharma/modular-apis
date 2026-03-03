using System;

namespace App.Core.Models.Patient.Consents
{
    public class PatientConsentDto
    {
        public int ClientId { get; set; }
        public int? GuardianId { get; set; }
        public string? GuardianName { get; set; }
        public string ConsentFormSignature { get; set; }
        public int? ConsentFormGroupId { get; set; }
        public DateTime SignOn { get; set; }
        public int Status { get; set; }
        public int? EmergencyContactId { get; set; }
        public string? EmergencyContactAddress { get; set; }
    }
}
