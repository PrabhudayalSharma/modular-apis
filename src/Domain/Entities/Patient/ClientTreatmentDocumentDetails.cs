using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientTreatmentDocumentDetails", Schema = "pat")]
    public class ClientTreatmentDocumentDetails : AuditableEntity
    {

        [ForeignKey("ClientTreatmentDocument_ClientTreatmentDocId")]
        [Required]
        public int ClientTreatmentDocId { get; set; }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClientTreatmentDocDetailsId { get; set; }

        [MaxLength(50)]
        [Required]
        public string DocumentName { get; set; } = string.Empty;

        [MaxLength(200)]
        [Required]
        public string DocumentURL { get; set; } = string.Empty;

        public ClientTreatmentDocument ClientTreatmentDocument_ClientTreatmentDocId { get; set; }
    }
}
