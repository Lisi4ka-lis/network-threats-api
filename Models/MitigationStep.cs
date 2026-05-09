using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NetworkThreats.Models
{
    [Table("mitigation_steps")]
    public class MitigationStep
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        // Второй столбец
        [ForeignKey("MitigationMethod")]
        [Column("mitigation_id")]
        public int MitigationId { get; set; }

        // Третий столбец - ВИРТУАЛЬНЫЙ (не сохраняется в БД)
        [NotMapped]
        public string MitigationName => MitigationMethod?.Name ?? string.Empty;

        [Column("step_order")]
        public int StepOrder { get; set; }

        [Required]
        [Column("action")]
        [StringLength(500)]
        public string Action { get; set; } = string.Empty;

        [Column("applicable_os")]
        [StringLength(100)]
        public string? ApplicableOs { get; set; }

        [Column("command_example")]
        [StringLength(1000)]
        public string? CommandExample { get; set; }

        public virtual MitigationMethod MitigationMethod { get; set; } = null!;
    }
}