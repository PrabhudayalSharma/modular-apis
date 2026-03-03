using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("UpdateHistory", Schema = "org")]
    public class UpdateHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int? TablePkId { get; set; }
        public string TableName { get; set; }
        public string ColumnName { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string Remarks { get; set; }
        public string HistBatchId { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        [Required]
        public DateTime CreatedOn { get; set; }
        public string CreatedIpAddress { get; set; }
        public int? DeletedBy { get; set; }
        public string DeletedIpAddress { get; set; }
        public DateTime? DeletedOn { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        public bool IsDeleted { get; set; }
        public int? LastModifiedBy { get; set; }
        public string LastModifiedIpAddress { get; set; }
        public DateTime? LastModifiedOn { get; set; }
    }
}
