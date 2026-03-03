using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientAddressContactInfoLog", Schema = "pat")]
    public class ClientAddressContactInfoLog : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long LogId { get; set; }

        [Required]
        public int ClientAddressContactInfoId { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        public string PrimaryAddress { get; set; } = string.Empty;

        [Required]
        public string AptOrUnit { get; set; } = string.Empty;

        [Required]
        public string CityName { get; set; } = string.Empty;
        public int? StateId { get; set; }
        public string ZipCode { get; set; }
        public int? VersionId { get; set; }

        [MaxLength(100)]
        public string Guid { get; set; }
    }
}
