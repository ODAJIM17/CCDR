using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCDR.Share.Entities
{
    public class FieldType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Type")]
        [Column(TypeName = "VARCHAR(55)")]
        public string Name { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }
}