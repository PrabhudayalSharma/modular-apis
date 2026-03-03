namespace App.Core.Models.Agency.ScreeningTools
{
    public class ScreeningToolFlterDto
    {
        public int ClientId { get; set; }
        public int TypeId { get; set; }
        public string? StartDate { get; set; } = null;
        public string? EndDate { get; set; } = null;
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
    }
}
