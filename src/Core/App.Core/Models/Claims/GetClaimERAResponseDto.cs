namespace App.Core.Models.Claims
{
    public class GetClaimERAResponseDto
    {
        public int Orgid { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string SearchKey { get; set; }
        public string SortField { get; set; }
        public string SortDirection { get; set; }
    }
}
