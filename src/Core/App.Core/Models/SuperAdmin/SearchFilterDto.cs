namespace App.Core.Models.SuperAdmin
{
    public class SearchFilterDto
    {
        public int TopCount { get; set; } = 10;
        public string SearchText { get; set; }
        public int ParentId { get; set; } = 0;
    }
}
