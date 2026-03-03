using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("EligibilityCheck", Schema = "clm")]
    public class EligibilityCheck : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EligibilityCheckId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public int Id { get; set; }
        public string ins_addr_1 { get; set; }
        public string ins_state { get; set; }
        public string ins_name_l { get; set; }
        public string plan_number { get; set; }
        public string group_number { get; set; }
        public string plan_begin_date { get; set; }
        public string ins_zip { get; set; }
        public string ins_dob { get; set; }
        public string ins_number { get; set; }
        public string elig_result_time { get; set; }
        public string ins_name_f { get; set; }
        public string ins_sex { get; set; }
        public string ins_city { get; set; }
        public string eligid { get; set; }
        public string elig_result_date { get; set; }
    }
}
