using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Claim
{
    [Table("ClearingHouse", Schema = "clm")]
    public class ClearingHouse : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClearingHouseId { get; set; }

        [MaxLength(255)]
        [Required]
        public string ClearingHouseName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string SenderID { get; set; }

        [MaxLength(50)]
        public string ReceiverID { get; set; }

        [MaxLength(50)]
        public string InterchangeQualifier { get; set; }

        [MaxLength(255)]
        public string FTPURL { get; set; }

        [MaxLength(50)]
        public string FTPUsername { get; set; }

        [MaxLength(50)]
        public string FTPPassword { get; set; }

        [MaxLength(255)]
        public string Path837 { get; set; }

        [MaxLength(255)]
        public string Path835 { get; set; }

        [MaxLength(255)]
        public string Path276 { get; set; }

        [MaxLength(255)]
        public string Path277 { get; set; }

        [MaxLength(255)]
        public string Path271 { get; set; }

        [Required]
        public int OrganizationID { get; set; }
    }
}
