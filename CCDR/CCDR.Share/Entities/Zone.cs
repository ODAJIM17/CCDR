using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CCDR.Share.Entities
{
    public class Zone
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Zone")]
        [Column(TypeName = "VARCHAR(5)")]
        public string Name { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }
}