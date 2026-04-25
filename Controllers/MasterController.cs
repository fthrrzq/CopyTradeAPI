using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CopyTradeAPI.Models;
using CopyTradeAPI.Models.DTOs;
using CopyTradeAPI.Services;

namespace CopyTradeAPI.Controllers
{
    [ApiController]
    [Route("api/master")]
    public class MasterController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly SignalService _signalService;

        public MasterController(AppDbContext context, SignalService signalService)
        {
            _context = context;
            _signalService = signalService;
        }

        // Register master baru
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterMasterDto dto)
        {
            var apiKey = Guid.NewGuid().ToString("N");

            var master = new Master
            {
                MasterName = dto.MasterName,
                ApiKey = apiKey,
                IsActive = true
            };

            await _context.Masters.AddAsync(master);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                MasterId = master.Id,
                MasterName = master.MasterName,
                ApiKey = master.ApiKey,
                Message = "Save this API Key for your EA!"
            });
        }

        // Master send entry signal
        [HttpPost("signal/send")]
        public async Task<IActionResult> SendSignal([FromBody] SendSignalDto dto)
        {
            // Validasi API Key
            var master = await _context.Masters
                .FirstOrDefaultAsync(m => m.ApiKey == dto.ApiKey && m.IsActive);

            if (master == null)
                return Unauthorized(new { error = "Invalid API Key" });

            var signal = await _signalService.SendEntrySignal(dto, master.Id);

            return Ok(new
            {
                SignalId = signal.Id,
                Status = signal.Status,
                Message = "Signal sent successfully",
                Timestamp = signal.CreatedAt
            });
        }

        // Master modify order
        [HttpPost("signal/modify")]
        public async Task<IActionResult> ModifySignal([FromBody] ModifySignalDto dto)
        {
            var master = await _context.Masters
                .FirstOrDefaultAsync(m => m.ApiKey == dto.ApiKey && m.IsActive);

            if (master == null)
                return Unauthorized(new { error = "Invalid API Key" });

            var signal = await _signalService.SendModifySignal(dto, master.Id);

            return Ok(new
            {
                SignalId = signal.Id,
                SignalType = "MODIFY",
                Ticket = dto.Ticket,
                Message = "Modify signal sent successfully"
            });
        }

        // Master close order
        [HttpPost("signal/close")]
        public async Task<IActionResult> CloseSignal([FromBody] CloseSignalDto dto)
        {
            var master = await _context.Masters
                .FirstOrDefaultAsync(m => m.ApiKey == dto.ApiKey && m.IsActive);

            if (master == null)
                return Unauthorized(new { error = "Invalid API Key" });

            var signal = await _signalService.SendCloseSignal(dto, master.Id);

            return Ok(new
            {
                SignalId = signal.Id,
                SignalType = "CLOSE",
                Ticket = dto.Ticket,
                Message = "Close signal sent successfully"
            });
        }

        // Master cek status signal
        [HttpGet("signal/status/{signalId}")]
        public async Task<IActionResult> GetSignalStatus(string apiKey, int signalId)
        {
            var master = await _context.Masters
                .FirstOrDefaultAsync(m => m.ApiKey == apiKey && m.IsActive);

            if (master == null)
                return Unauthorized(new { error = "Invalid API Key" });

            var status = await _signalService.GetSignalStatus(master.Id, signalId);

            if (status == null)
                return NotFound(new { error = "Signal not found" });

            return Ok(status);
        }

        // Master lihat semua slave yang mengikuti
        [HttpGet("slaves")]
        public async Task<IActionResult> GetMySlaves(string apiKey)
        {
            var master = await _context.Masters
                .FirstOrDefaultAsync(m => m.ApiKey == apiKey && m.IsActive);

            if (master == null)
                return Unauthorized(new { error = "Invalid API Key" });

            var slaves = await _context.Slaves
                .Where(s => s.MasterId == master.Id)
                .Select(s => new
                {
                    s.Id,
                    s.SlaveName,
                    s.ApiKey,
                    s.CopyMultiplier,
                    s.IsActive,
                    s.LastSignalId,
                    s.CreatedAt
                })
                .ToListAsync();

            return Ok(slaves);
        }

        public class RegisterMasterDto
        {
            public string MasterName { get; set; } = string.Empty;
        }
    }
}