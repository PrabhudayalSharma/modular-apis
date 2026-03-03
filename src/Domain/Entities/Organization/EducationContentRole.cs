using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("EducationContentRole", Schema = "org")]
    public class EducationContentRole
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EContentRoleId { get; set; }
        [ForeignKey("educationContents")]
        public int EContentId { get; set; }
        public int AgencyRoleId { get; set; }
        public EducationContents educationContents { get; set; }

    }
}
