using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.SuperAdmin
{
    [Table("MasterFAQs", Schema = "dbo")]
    public class MasterFAQs : AuditableEntity
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MasterFAQId { get; set; }

        [MaxLength(2000)]
        [Required]
        public string Question { get; set; }

        [MaxLength(4000)]
        [Required]
        public string Answer { get; set; }
    }
}
