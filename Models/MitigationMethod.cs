using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NetworkThreats.Models
{
    [Table("mitigation_methods")]
    public class MitigationMethod
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("type")]
        [StringLength(50)]
        [Required]
        public string Type { get; set; } = "preventive";

        [Column("short_description")]
        [StringLength(1000)]
        public string? ShortDescription { get; set; }

        // Связи
        public ICollection<ThreatMitigation> ThreatMitigations { get; set; } = new List<ThreatMitigation>();
        public ICollection<MitigationStep> MitigationSteps { get; set; } = new List<MitigationStep>();
    }
}