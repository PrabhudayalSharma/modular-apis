namespace App.Core.Models.Agency.ScreeningTools
{
    public class GetScreeningToolAnswersResponse
    {
        public int ScreeningToolAnswerId { get; set; }
        public int QuestionId { get; set; }
        public int TypeId { get; set; }
        public int ClientId { get; set; }
        public int OrganizationId { get; set; }
        public int Answer { get; set; }
        public int Version { get; set; }
        public int ScreeningToolId { get; set; }
        public string Question { get; set; }
    }
}
