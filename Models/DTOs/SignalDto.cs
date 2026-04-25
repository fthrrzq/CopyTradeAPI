namespace CopyTradeAPI.Models.DTOs
{
    // Untuk Master EA mengirim sinyal
    public class SendSignalDto
    {
        public string ApiKey { get; set; } = string.Empty;
        public string OrderType { get; set; } = string.Empty; // OP_BUY, OP_SELL, etc
        public string Symbol { get; set; } = string.Empty;
        public double Volume { get; set; }
        public double Price { get; set; }
        public double StopLoss { get; set; } = 0;
        public double TakeProfit { get; set; } = 0;
        public string? Comment { get; set; }
        public int MagicNumber { get; set; } = 0;
        public DateTime? Expiration { get; set; }
    }

    // Untuk Master EA modify order
    public class ModifySignalDto
    {
        public string ApiKey { get; set; } = string.Empty;
        public int Ticket { get; set; }
        public double? Price { get; set; }
        public double? StopLoss { get; set; }
        public double? TakeProfit { get; set; }
    }

    // Untuk Master EA close order
    public class CloseSignalDto
    {
        public string ApiKey { get; set; } = string.Empty;
        public int Ticket { get; set; }
    }

    // Untuk Slave EA mengambil sinyal
    public class GetSignalResponseDto
    {
        public int SignalId { get; set; }
        public string OrderType { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
        public double Volume { get; set; }
        public double Price { get; set; }
        public double StopLoss { get; set; }
        public double TakeProfit { get; set; }
        public string? Comment { get; set; }
        public int MagicNumber { get; set; }
        public DateTime? Expiration { get; set; }
        public string SignalType { get; set; } = string.Empty; // ENTRY, MODIFY, CLOSE
        public int? Ticket { get; set; } // Untuk modify/close
    }

    // Untuk Slave EA report hasil eksekusi
    public class ExecutionResultDto
    {
        public string ApiKey { get; set; } = string.Empty;
        public int SignalId { get; set; }
        public bool IsSuccess { get; set; }
        public int? ResultTicket { get; set; }
        public string? ResultMessage { get; set; }
    }
}