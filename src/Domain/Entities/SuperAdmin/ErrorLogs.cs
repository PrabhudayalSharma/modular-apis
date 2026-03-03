using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.SuperAdmin
{
    [Table("ErrorLogs", Schema = "dbo")]
    public class ErrorLogs : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        [Required]
        public int status_code { get; set; }
        public string error_description { get; set; }
        public string inner_exception { get; set; }
        public string source { get; set; }
        public string stack_trace { get; set; }
        public DateTime? error_time { get; set; }
        public bool? active { get; set; }

        [Required]
        public DateTime created_datetime { get; set; }

        [Required]
        public int created_by { get; set; }
        public DateTime? modified_datetime { get; set; }
        public int? modified_by { get; set; }
    }
}
