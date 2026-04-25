using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CopyTradeAPI.Models
{
    [Table("slaves")]
    public class Slave
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("slave_name")]
        public string SlaveName { get; set; } = string.Empty;

        [Column("api_key")]
        public string ApiKey { get; set; } = string.Empty;

        [Column("master_id")]
        public int MasterId { get; set; } // Slave mengcopy master siapa

        [Column("copy_multiplier")]
        public decimal CopyMultiplier { get; set; } = 1.0m; // Lot multiplier

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("last_signal_id")]
        public int LastSignalId { get; set; } = 0; // Untuk tracking sinyal terakhir

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("MasterId")]
        public Master Master { get; set; } = null!;
    }
}