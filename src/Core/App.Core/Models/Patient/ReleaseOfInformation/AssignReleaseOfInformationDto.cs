namespace App.Core.Models.Patient.ReleaseOfInformation
{
    public class AssignReleaseOfInformationDto
    {
        public int ReleaseOfInformationId { get; set; }
        public int? ClientId { get; set; }
        public int? ProviderId { get; set; }
        public bool IsComplete { get; set; } = false;
        public string? Notes { get; set; }
    }
}
