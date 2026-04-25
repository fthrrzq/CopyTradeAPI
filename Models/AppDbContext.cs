using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace CopyTradeAPI.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Master> Masters { get; set; }
        public DbSet<Slave> Slaves { get; set; }
        public DbSet<Signal> Signals { get; set; }
        public DbSet<ExecutionLog> ExecutionLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Index untuk performa
            modelBuilder.Entity<Signal>()
                .HasIndex(s => new { s.MasterId, s.IsProcessed, s.Status })
                .HasDatabaseName("idx_signals_fetch");

            modelBuilder.Entity<Signal>()
                .HasIndex(s => s.CreatedAt)
                .HasDatabaseName("idx_signals_created");
        }
    }
}