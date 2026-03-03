namespace App.Core.Models.Claims
{
    public class GetAcknowledgedClaimsDto
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string SearchText { get; set; }
    }
}
