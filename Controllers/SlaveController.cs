using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CopyTradeAPI.Models;
using CopyTradeAPI.Models.DTOs;
using CopyTradeAPI.Services;

namespace CopyTradeAPI.Controllers
{
    [ApiController]
    [Route("api/slave")]
    public class SlaveController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly SignalService _signalService;

        public SlaveController(AppDbContext context, SignalService signalService)
        {
            _context = context;
            _signalService = signalService;
        }

        // Register slave baru
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterSlaveDto dto)
        {
            // Cek master exists
            var master = await _context.Masters.FindAsync(dto.MasterId);
            if (master == null)
                return BadRequest(new { error = "Master not found" });

            var apiKey = Guid.NewGuid().ToString("N");

            var slave = new Slave
            {
                SlaveName = dto.SlaveName,
                ApiKey = apiKey,
                MasterId = dto.MasterId,
                CopyMultiplier = dto.CopyMultiplier,
                IsActive = true
            };

            await _context.Slaves.AddAsync(slave);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                SlaveId = slave.Id,
                SlaveName = slave.SlaveName,
                ApiKey = slave.ApiKey,
                MasterId = slave.MasterId,
                CopyMultiplier = slave.CopyMultiplier,
                Message = "Save this API Key for your Slave EA!"
            });
        }

        // Slave ambil sinyal (polling)
        [HttpGet("signal/get")]
        public async Task<IActionResult> GetSignal([FromQuery] string apiKey)
        {
            var slave = await _context.Slaves
                .FirstOrDefaultAsync(s => s.ApiKey == apiKey && s.IsActive);

            if (slave == null)
                return Unauthorized(new { error = "Invalid API Key" });

            var signal = await _signalService.GetPendingSignal(slave.Id);

            if (signal == null)
                return Ok(new { hasSignal = false });

            return Ok(new
            {
                hasSignal = true,
                signal = signal
            });
        }

        // Slave report execution result
        [HttpPost("signal/report")]
        public async Task<IActionResult> ReportExecution([FromBody] ExecutionResultDto dto)
        {
            var slave = await _context.Slaves
                .FirstOrDefaultAsync(s => s.ApiKey == dto.ApiKey && s.IsActive);

            if (slave == null)
                return Unauthorized(new { error = "Invalid API Key" });

            var result = await _signalService.ReportExecution(dto, slave.Id);

            if (!result)
                return NotFound(new { error = "Signal not found" });

            return Ok(new { message = "Execution reported successfully" });
        }

        // Slave update last signal id
        [HttpPost("signal/sync")]
        public async Task<IActionResult> SyncSignal(string apiKey, int lastSignalId)
        {
            var slave = await _context.Slaves
                .FirstOrDefaultAsync(s => s.ApiKey == apiKey && s.IsActive);

            if (slave == null)
                return Unauthorized(new { error = "Invalid API Key" });

            slave.LastSignalId = lastSignalId;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Synced" });
        }

        // Slave update settings
        [HttpPut("settings")]
        public async Task<IActionResult> UpdateSettings(string apiKey, [FromBody] UpdateSlaveSettingsDto dto)
        {
            var slave = await _context.Slaves
                .FirstOrDefaultAsync(s => s.ApiKey == apiKey && s.IsActive);

            if (slave == null)
                return Unauthorized(new { error = "Invalid API Key" });

            if (dto.CopyMultiplier.HasValue)
                slave.CopyMultiplier = dto.CopyMultiplier.Value;

            if (dto.IsActive.HasValue)
                slave.IsActive = dto.IsActive.Value;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Settings updated",
                slave.SlaveName,
                slave.CopyMultiplier,
                slave.IsActive
            });
        }

        public class RegisterSlaveDto
        {
            public string SlaveName { get; set; } = string.Empty;
            public int MasterId { get; set; }
            public decimal CopyMultiplier { get; set; } = 1.0m;
        }

        public class UpdateSlaveSettingsDto
        {
            public decimal? CopyMultiplier { get; set; }
            public bool? IsActive { get; set; }
        }
    }
}