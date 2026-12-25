using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCDR.Share.Entities
{
    public class CodeType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Case Type")]
        [Column(TypeName = "VARCHAR(30)")]
        public string Name { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }
}