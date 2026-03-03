using System;

namespace App.Core.Models.Patient.ReleaseOfInformation
{
    public class AssignReleaseOfInformationResponse
    {
        public int ReleaseOfInformationId { get; set; }
        public int? ClientId { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? Notes { get; set; }
        public bool IsComplete { get; set; } = false;
    }
}
