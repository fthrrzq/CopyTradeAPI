using Microsoft.EntityFrameworkCore;
using CopyTradeAPI.Models;
using CopyTradeAPI.Models.DTOs;

namespace CopyTradeAPI.Services
{
    public class SignalService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<SignalService> _logger;

        public SignalService(AppDbContext context, ILogger<SignalService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Master mengirim sinyal entry
        public async Task<Signal> SendEntrySignal(SendSignalDto dto, int masterId)
        {
            var signal = new Signal
            {
                MasterId = masterId,
                OrderType = dto.OrderType,
                Symbol = dto.Symbol,
                Volume = dto.Volume,
                Price = dto.Price,
                StopLoss = dto.StopLoss,
                TakeProfit = dto.TakeProfit,
                Comment = dto.Comment,
                MagicNumber = dto.MagicNumber,
                Expiration = dto.Expiration,
                SignalType = "ENTRY",
                Status = "PENDING",
                IsProcessed = false,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Signals.AddAsync(signal);
            await _context.SaveChangesAsync();

            _logger.LogInformation("New entry signal received from master {MasterId}: {OrderType} {Symbol}",
                masterId, dto.OrderType, dto.Symbol);

            return signal;
        }

        // Master mengirim sinyal modify
        public async Task<Signal> SendModifySignal(ModifySignalDto dto, int masterId)
        {
            var signal = new Signal
            {
                MasterId = masterId,
                SignalType = "MODIFY",
                Ticket = dto.Ticket,
                Price = dto.Price ?? 0,
                StopLoss = dto.StopLoss ?? 0,
                TakeProfit = dto.TakeProfit ?? 0,
                Status = "PENDING",
                IsProcessed = false,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Signals.AddAsync(signal);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Modify signal received for ticket {Ticket}", dto.Ticket);

            return signal;
        }

        // Master mengirim sinyal close
        public async Task<Signal> SendCloseSignal(CloseSignalDto dto, int masterId)
        {
            var signal = new Signal
            {
                MasterId = masterId,
                SignalType = "CLOSE",
                Ticket = dto.Ticket,
                Status = "PENDING",
                IsProcessed = false,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Signals.AddAsync(signal);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Close signal received for ticket {Ticket}", dto.Ticket);

            return signal;
        }

        // Slave mengambil sinyal yang belum diproses
        public async Task<GetSignalResponseDto?> GetPendingSignal(int slaveId)
        {
            var slave = await _context.Slaves
                .Include(s => s.Master)
                .FirstOrDefaultAsync(s => s.Id == slaveId && s.IsActive);

            if (slave == null)
                return null;

            // Ambil sinyal yang belum diproses dari master yang diikuti
            var signal = await _context.Signals
                .Where(s => s.MasterId == slave.MasterId
                    && !s.IsProcessed
                    && s.Status == "PENDING")
                .OrderBy(s => s.CreatedAt)
                .FirstOrDefaultAsync();

            if (signal == null)
                return null;

            // Apply lot multiplier dari slave
            var volume = signal.Volume * (double)slave.CopyMultiplier;

            var response = new GetSignalResponseDto
            {
                SignalId = signal.Id,
                OrderType = signal.OrderType,
                Symbol = signal.Symbol,
                Volume = volume,
                Price = signal.Price,
                StopLoss = signal.StopLoss,
                TakeProfit = signal.TakeProfit,
                Comment = signal.Comment,
                MagicNumber = signal.MagicNumber,
                Expiration = signal.Expiration,
                SignalType = signal.SignalType,
                Ticket = signal.Ticket
            };

            // Tandai sinyal sedang diproses (optional)
            signal.IsProcessed = true;
            signal.ProcessedBy = slaveId;
            signal.ProcessedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return response;
        }

        // Slave melaporkan hasil eksekusi
        public async Task<bool> ReportExecution(ExecutionResultDto dto, int slaveId)
        {
            var signal = await _context.Signals.FindAsync(dto.SignalId);
            if (signal == null)
                return false;

            signal.Status = dto.IsSuccess ? "EXECUTED" : "FAILED";

            var log = new ExecutionLog
            {
                SlaveId = slaveId,
                SignalId = dto.SignalId,
                Action = "EXECUTE",
                ResultTicket = dto.ResultTicket,
                ResultMessage = dto.ResultMessage,
                IsSuccess = dto.IsSuccess,
                CreatedAt = DateTime.UtcNow
            };

            await _context.ExecutionLogs.AddAsync(log);
            await _context.SaveChangesAsync();

            return true;
        }

        // Get signal status untuk master
        public async Task<object> GetSignalStatus(int masterId, int signalId)
        {
            var signal = await _context.Signals
                .Include(s => s.Master)
                .FirstOrDefaultAsync(s => s.Id == signalId && s.MasterId == masterId);

            if (signal == null)
                return null;

            var executions = await _context.ExecutionLogs
                .Where(e => e.SignalId == signalId)
                .ToListAsync();

            var slaves = await _context.Slaves
                .Where(s => s.MasterId == masterId)
                .ToListAsync();

            return new
            {
                SignalId = signal.Id,
                SignalType = signal.SignalType,
                Status = signal.Status,
                CreatedAt = signal.CreatedAt,
                ProcessedAt = signal.ProcessedAt,
                TotalSlaves = slaves.Count,
                ExecutedCount = executions.Count(e => e.IsSuccess),
                FailedCount = executions.Count(e => !e.IsSuccess),
                Executions = executions
            };
        }
    }
}