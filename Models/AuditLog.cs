using System.ComponentModel.DataAnnotations;

namespace TP1_2_3_4.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string EntityName { get; set; } = string.Empty;

        [Required]
        public int EntityId { get; set; }

        [Required]
        [StringLength(50)]
        public string Action { get; set; } = string.Empty; // Insert, Update, Delete

        public DateTime Timestamp { get; set; }

        public string? OldValues { get; set; }

        public string? NewValues { get; set; }
    }
}
