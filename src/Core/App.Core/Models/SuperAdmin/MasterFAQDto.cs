namespace App.Core.Models.SuperAdmin
{
    public class MasterFAQDto
    {
        public int MasterFAQId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }

        public bool IsActive { get; set; } = true;
        public string Action { get; set; }
    }

    public class MasterFAQResponseDto
    {
        public int MasterFAQId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public bool IsActive { get; set; }
        public int TotalRecord { get; set; }
    }
}
