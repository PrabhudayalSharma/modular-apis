namespace App.Core.Models.Agency.ScreeningTools
{
    public class GetAssignedScreeningToolResponse
    {
        public int ScreeningToolId { get; set; }
        public int TypeId { get; set; }
        public string TypeName { get; set; }
        public int? ClientId { get; set; }
        public bool IsComplete { get; set; }
        public int AssignedToId { get; set; }
    }
}
