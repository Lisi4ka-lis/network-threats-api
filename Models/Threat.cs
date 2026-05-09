using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NetworkThreats.Models
{
    [Table("threats")]
    public class Threat
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        // Внешний ключ для категории (3-й столбец)
        [ForeignKey("Category")]
        [Column("category_id")]
        public int CategoryId { get; set; }

        // ========= ВИРТУАЛЬНОЕ ПОЛЕ (не сохраняется в БД) =========
        // Возвращает имя категории автоматически из связанной таблицы
        [NotMapped]
        public string CategoryName => Category?.Name ?? string.Empty;

        [Required]
        [Column("short_description")]
        [StringLength(2000)]
        public string ShortDescription { get; set; } = string.Empty;

        [Column("attack_vector")]
        [StringLength(500)]
        public string? AttackVector { get; set; }

        [Column("severity")]
        [StringLength(20)]
        [Required]
        public string Severity { get; set; } = "medium";

        [Column("first_detected_year")]
        public int? FirstDetectedYear { get; set; }

        // Навигационное свойство
        public virtual ThreatCategory Category { get; set; } = null!;

        // Связи
        public ICollection<ThreatMitigation> ThreatMitigations { get; set; } = new List<ThreatMitigation>();
        public ICollection<AttackExample> AttackExamples { get; set; } = new List<AttackExample>();
    }
}
