using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("NotesForClaim", Schema = "clm")]
    public class NotesForClaim : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int NotesForClaimId { get; set; }
        public int? ClaimServiceLineId { get; set; }
        public string notes { get; set; }

        [ForeignKey("Claims_ClaimId")]
        public int? ClaimId { get; set; }

        public Claims Claims_ClaimId { get; set; }
    }
}
