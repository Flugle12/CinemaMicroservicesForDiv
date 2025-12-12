using System;
using Cinema.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Cinema.API.Data;

public class CinemaDbContext : DbContext
{
    public CinemaDbContext(DbContextOptions<CinemaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Hall> Halls { get; set; }
    public DbSet<Seat> Seats { get; set; }
    public DbSet<CinemaSession> CinemaSessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Hall relationships
        modelBuilder.Entity<Hall>()
            .HasMany(h => h.Seats)
            .WithOne(s => s.Hall)
            .HasForeignKey(s => s.HallId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Hall>()
            .HasMany(h => h.Sessions)
            .WithOne(s => s.Hall)
            .HasForeignKey(s => s.HallId)
            .OnDelete(DeleteBehavior.Cascade);

        // Seat unique constraint
        modelBuilder.Entity<Seat>()
            .HasIndex(s => new { s.HallId, s.RowNumber, s.SeatNumber })
            .IsUnique();
    }
}
