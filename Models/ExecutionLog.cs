using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CopyTradeAPI.Models
{
    [Table("execution_logs")]
    public class ExecutionLog
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("slave_id")]
        public int SlaveId { get; set; }

        [Column("signal_id")]
        public int SignalId { get; set; }

        [Column("action")]
        public string Action { get; set; } = string.Empty; // SEND, RECEIVE, EXECUTE, ERROR

        [Column("result_ticket")]
        public int? ResultTicket { get; set; }

        [Column("result_message")]
        public string? ResultMessage { get; set; }

        [Column("is_success")]
        public bool IsSuccess { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}