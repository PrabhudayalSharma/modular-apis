using System;

namespace App.Core.Models.Agency.ScreeningTools
{
    public class GetCompletedScreeningToolResponse
    {
        public int ScreeningToolId { get; set; }
        public int TypeId { get; set; }
        public int? ClientId { get; set; }
        public int? Score { get; set; }
        public int AssignedToId { get; set; }
        public int? ProviderId { get; set; }
        public int? Version { get; set; }
        public string? Result { get; set; }
        public DateTime CreatedOn { get; set; }
        public bool IsComplete { get; set; }
        public int totalrecords { get; set; }
    }
}
