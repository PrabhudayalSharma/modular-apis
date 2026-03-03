using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("EducationContentCategory", Schema = "org")]
    public class EducationContentCategory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EContentCategoryId { get; set; }
        [ForeignKey("educationContents")]
        public int EContentId { get; set; }
        public int CategoryId { get; set; }
        public EducationContents educationContents { get; set; }
    }
}
