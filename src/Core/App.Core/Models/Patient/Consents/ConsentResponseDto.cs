using System;

namespace App.Core.Models.Patient.Consents
{
    public class ConsentResponseDto
    {
        public int ConsentsId { get; set; }
        public int ClientId { get; set; }
        public int? GuardianId { get; set; }
        public string Signature { get; set; }
        public DateTime? SignOn { get; set; }
        public int FormTypeId { get; set; }
        public string Status { get; set; }

        //Guardian Details as EmergencyContact
        public string GuardianFirstName { get; set; }
        public string GuardianMiddleInitail { get; set; }
        public string GuardianLastName { get; set; }
        public string GuardianDOB { get; set; }
        public string GuardianPhones { get; set; }
        public string GuardianEmail { get; set; }
        public int? Suffix { get; set; }
        public int? RelationshipId { get; set; }

    }
}
