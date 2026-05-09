using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NetworkThreats.Models
{
    [Table("threat_categories")]
    public class ThreatCategory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("description")]
        [StringLength(500)]
        public string? Description { get; set; }

        // Навигационное свойство: одна категория → много угроз
        public ICollection<Threat> Threats { get; set; } = new List<Threat>();
    }
}