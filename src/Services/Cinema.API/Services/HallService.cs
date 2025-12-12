using System;
using Cinema.API.Data;
using Cinema.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Cinema.API.Services;

public interface IHallService
{
    Task<IEnumerable<Hall>> GetAllHallsAsync();
    Task<Hall> GetHallByIdAsync(int id);
    Task<Hall> CreateHallAsync(Hall hall);
    Task<Hall> UpdateHallAsync(int id, Hall hall);
    Task<bool> DeleteHallAsync(int id);
    Task<IEnumerable<Seat>> GetHallSeatsAsync(int hallId);
    Task<bool> HallExistsAsync(int id);
}

public class HallService : IHallService
{
    private readonly CinemaDbContext _context;
    private readonly ILogger<HallService> _logger;

    public HallService(CinemaDbContext context, ILogger<HallService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Hall>> GetAllHallsAsync()
    {
        _logger.LogInformation("Fetching all halls");
        return await _context.Halls.Include(h => h.Seats).ToListAsync();
    }

    public async Task<Hall> GetHallByIdAsync(int id)
    {
        _logger.LogInformation($"Fetching hall {id}");
        return await _context.Halls
            .Include(h => h.Seats)
            .FirstOrDefaultAsync(h => h.Id == id);
    }

    public async Task<Hall> CreateHallAsync(Hall hall)
    {
        _logger.LogInformation($"Creating hall: {hall.Name}");

        hall.CreatedAt = DateTime.UtcNow;

        // Create seats for the hall
        var seats = new List<Seat>();
        for (int row = 1; row <= hall.RowCount; row++)
        {
            for (int seat = 1; seat <= hall.SeatsPerRow; seat++)
            {
                seats.Add(new Seat
                {
                    RowNumber = row,
                    SeatNumber = seat,
                    IsActive = true
                });
            }
        }

        hall.Seats = seats;
        _context.Halls.Add(hall);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Hall created with id {hall.Id}");
        return hall;
    }

    public async Task<Hall> UpdateHallAsync(int id, Hall hall)
    {
        _logger.LogInformation($"Updating hall {id}");

        var existingHall = await _context.Halls.FirstOrDefaultAsync(h => h.Id == id);
        if (existingHall == null)
            throw new KeyNotFoundException($"Hall with id {id} not found");

        existingHall.Name = hall.Name;
        existingHall.Description = hall.Description;

        _context.Halls.Update(existingHall);
        await _context.SaveChangesAsync();

        return existingHall;
    }

    public async Task<bool> DeleteHallAsync(int id)
    {
        _logger.LogInformation($"Deleting hall {id}");

        var hall = await _context.Halls.FirstOrDefaultAsync(h => h.Id == id);
        if (hall == null)
            return false;

        _context.Halls.Remove(hall);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<Seat>> GetHallSeatsAsync(int hallId)
    {
        _logger.LogInformation($"Fetching seats for hall {hallId}");
        return await _context.Seats.Where(s => s.HallId == hallId).ToListAsync();
    }

    public async Task<bool> HallExistsAsync(int id)
    {
        return await _context.Halls.AnyAsync(h => h.Id == id);
    }
}
