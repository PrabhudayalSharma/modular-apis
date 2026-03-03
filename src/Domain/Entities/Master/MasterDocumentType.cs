using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterDocumentType", Schema = "mst")]
    public class MasterDocumentType : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DocumentTypeID { get; set; }

        [MaxLength(50)]
        [Required]
        public string DocumentName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
