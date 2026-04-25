using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CopyTradeAPI.Models
{
    [Table("signals")]
    public class Signal
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("master_id")]
        public int MasterId { get; set; }

        [Column("order_type")]
        public string OrderType { get; set; } = string.Empty; // OP_BUY, OP_SELL, OP_BUYLIMIT, OP_SELLLIMIT, OP_BUYSTOP, OP_SELLSTOP

        [Column("symbol")]
        public string Symbol { get; set; } = string.Empty;

        [Column("volume")]
        public double Volume { get; set; } // Lot size

        [Column("price")]
        public double Price { get; set; } // Entry price

        [Column("sl")]
        public double StopLoss { get; set; } = 0;

        [Column("tp")]
        public double TakeProfit { get; set; } = 0;

        [Column("comment")]
        public string? Comment { get; set; }

        [Column("magic")]
        public int MagicNumber { get; set; } = 0;

        [Column("expiration")]
        public DateTime? Expiration { get; set; } // Untuk pending order

        [Column("signal_type")]
        public string SignalType { get; set; } = "ENTRY"; // ENTRY, MODIFY, CLOSE, DELETE

        [Column("ticket")]
        public int? Ticket { get; set; } // Order ticket untuk modify/close

        [Column("status")]
        public string Status { get; set; } = "PENDING"; // PENDING, EXECUTED, CLOSED, EXPIRED

        [Column("is_processed")]
        public bool IsProcessed { get; set; } = false; // Sudah diambil slave?

        [Column("processed_by")]
        public int? ProcessedBy { get; set; } // Slave ID yang mengambil

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("processed_at")]
        public DateTime? ProcessedAt { get; set; }

        [ForeignKey("MasterId")]
        public Master Master { get; set; } = null!;
    }
}