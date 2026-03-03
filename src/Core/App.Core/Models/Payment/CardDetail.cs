using System;

namespace App.Core.Models.Payment
{
    public class CardDetail
    {
        public string PaymentIntentId { get; set; }
        public string CardBrand { get; set; }
        public string CardNumber { get; set; }
        public Int64 CardExpiryMonth { get; set; }
        public Int64 CardExpiryYear { get; set; }
    }
}
