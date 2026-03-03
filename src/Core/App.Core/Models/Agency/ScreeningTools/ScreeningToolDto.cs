namespace App.Core.Models.Agency.ScreeningTools
{
    public class ScreeningToolDto
    {
        public int TypeId { get; set; }
        public int? ClientId { get; set; }
        public int? ProviderId { get; set; }
        public int OrganizationId { get; set; }
        public int AssignedToId { get; set; }
    }
}
