namespace App.Core.Models.Payment
{
    public class StripeRequestModel
    {
        public string SourceToken { get; set; }
        public decimal amount { get; set; }
        public string Customer_Name { get; set; }
        public string Customer_Email { get; set; }
    }
}
