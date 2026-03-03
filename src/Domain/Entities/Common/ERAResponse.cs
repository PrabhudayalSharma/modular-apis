using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Common
{
    [Table("ERAResponse", Schema = "dbo")]
    public class ERAResponse : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ERAResponseId { get; set; }
        public int? last_eraid { get; set; }
        public string check_number { get; set; }
        public string payer_companyid { get; set; }
        public string paid_amount { get; set; }
        public string payment_format { get; set; }
        public string payerid { get; set; }
        public string prov_name { get; set; }
        public int? eraid { get; set; }
        public string prov_account { get; set; }
        public string payment_method { get; set; }
        public string paid_date { get; set; }
        public string payer_name { get; set; }
        public string pcn { get; set; }
        public string claim_received_date { get; set; }
        public string total_paid { get; set; }
        public string TotalCharge { get; set; }
    }
}
