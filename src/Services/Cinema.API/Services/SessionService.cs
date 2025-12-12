using System;
using Cinema.API.Data;
using Cinema.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Cinema.API.Services;

public interface ISessionService
{
    Task<IEnumerable<CinemaSession>> GetAllSessionsAsync();
    Task<IEnumerable<CinemaSession>> GetSessionsByHallAsync(int hallId);
    Task<IEnumerable<CinemaSession>> GetUpcomingSessionsAsync();
    Task<CinemaSession> GetSessionByIdAsync(int id);
    Task<CinemaSession> CreateSessionAsync(CinemaSession session);
    Task<CinemaSession> UpdateSessionAsync(int id, CinemaSession session);
    Task<bool> DeleteSessionAsync(int id);
    Task<bool> SessionExistsAsync(int id);
}

public class SessionService : ISessionService
{
    private readonly CinemaDbContext _context;
    private readonly ILogger<SessionService> _logger;

    public SessionService(CinemaDbContext context, ILogger<SessionService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<CinemaSession>> GetAllSessionsAsync()
    {
        _logger.LogInformation("Fetching all sessions");
        return await _context.CinemaSessions.Include(s => s.Hall).ToListAsync();
    }

    public async Task<IEnumerable<CinemaSession>> GetSessionsByHallAsync(int hallId)
    {
        _logger.LogInformation($"Fetching sessions for hall {hallId}");
        return await _context.CinemaSessions
            .Where(s => s.HallId == hallId)
            .Include(s => s.Hall)
            .ToListAsync();
    }

    public async Task<IEnumerable<CinemaSession>> GetUpcomingSessionsAsync()
    {
        _logger.LogInformation("Fetching upcoming sessions");
        return await _context.CinemaSessions
            .Where(s => s.StartTime > DateTime.UtcNow)
            .OrderBy(s => s.StartTime)
            .Include(s => s.Hall)
            .ToListAsync();
    }

    public async Task<CinemaSession> GetSessionByIdAsync(int id)
    {
        _logger.LogInformation($"Fetching session {id}");
        return await _context.CinemaSessions
            .Include(s => s.Hall)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<CinemaSession> CreateSessionAsync(CinemaSession session)
    {
        _logger.LogInformation($"Creating session: {session.MovieTitle}");

        // Verify hall exists
        var hallExists = await _context.Halls.AnyAsync(h => h.Id == session.HallId);
        if (!hallExists)
            throw new KeyNotFoundException($"Hall with id {session.HallId} not found");

        session.CreatedAt = DateTime.UtcNow;
        
        // Set available seats to hall capacity
        var hall = await _context.Halls.FirstOrDefaultAsync(h => h.Id == session.HallId);
        session.AvailableSeats = hall.Capacity;

        _context.CinemaSessions.Add(session);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Session created with id {session.Id}");
        return session;
    }

    public async Task<CinemaSession> UpdateSessionAsync(int id, CinemaSession session)
    {
        _logger.LogInformation($"Updating session {id}");

        var existingSession = await _context.CinemaSessions.FirstOrDefaultAsync(s => s.Id == id);
        if (existingSession == null)
            throw new KeyNotFoundException($"Session with id {id} not found");

        existingSession.MovieTitle = session.MovieTitle;
        existingSession.StartTime = session.StartTime;
        existingSession.EndTime = session.EndTime;
        existingSession.TicketPrice = session.TicketPrice;
        existingSession.Description = session.Description;
        existingSession.Genre = session.Genre;

        _context.CinemaSessions.Update(existingSession);
        await _context.SaveChangesAsync();

        return existingSession;
    }

    public async Task<bool> DeleteSessionAsync(int id)
    {
        _logger.LogInformation($"Deleting session {id}");

        var session = await _context.CinemaSessions.FirstOrDefaultAsync(s => s.Id == id);
        if (session == null)
            return false;

        _context.CinemaSessions.Remove(session);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> SessionExistsAsync(int id)
    {
        return await _context.CinemaSessions.AnyAsync(s => s.Id == id);
    }
}