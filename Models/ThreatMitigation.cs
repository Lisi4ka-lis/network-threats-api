using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NetworkThreats.Models
{
    [Table("threat_mitigation")]
    public class ThreatMitigation
    {
        // Первый столбец
        [Column("threat_id")]
        public int ThreatId { get; set; }

        // Второй столбец - ВИРТУАЛЬНЫЙ (не сохраняется в БД)
        [NotMapped]
        public string ThreatName => Threat?.Name ?? string.Empty;

        // Третий столбец
        [Column("mitigation_id")]
        public int MitigationId { get; set; }

        // Четвёртый столбец - ВИРТУАЛЬНЫЙ (не сохраняется в БД)
        [NotMapped]
        public string MitigationName => MitigationMethod?.Name ?? string.Empty;

        [Column("effectiveness")]
        [StringLength(20)]
        public string? Effectiveness { get; set; }

        [Column("notes")]
        [StringLength(500)]
        public string? Notes { get; set; }

        // Навигационные свойства
        [ForeignKey("ThreatId")]
        public virtual Threat Threat { get; set; } = null!;

        [ForeignKey("MitigationId")]
        public virtual MitigationMethod MitigationMethod { get; set; } = null!;
    }
}