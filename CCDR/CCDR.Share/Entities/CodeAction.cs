using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCDR.Share.Entities
{
    public class CodeAction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Actions")]
        [Column(TypeName = "VARCHAR(50)")]
        public string Name { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }
}