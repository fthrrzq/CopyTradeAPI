using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CopyTradeAPI.Models
{
    [Table("masters")]
    public class Master
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("master_name")]
        public string MasterName { get; set; } = string.Empty;

        [Column("api_key")]
        public string ApiKey { get; set; } = string.Empty; // Untuk autentikasi

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Signal> Signals { get; set; } = new List<Signal>();
    }
}