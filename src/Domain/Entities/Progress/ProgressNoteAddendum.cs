using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("ProgressNoteAddendum", Schema = "prog")]
    public class ProgressNoteAddendum : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AddendumId { get; set; }
        public string Description { get; set; }

        [Required]
        public int ProgressNotesId { get; set; }

        [MaxLength(300)]
        public string SignatureData { get; set; }

        [MaxLength(20)]
        public string Status { get; set; }
        public DateTime? SignOn { get; set; }

        [MaxLength(60)]
        public string SignByName { get; set; }

        [MaxLength(40)]
        public string usertype { get; set; }
    }
}
