using System;
using Booking.API.Data;
using Booking.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Booking.API.Services;

public interface IBookingService
{
    Task<Models.Booking> CreateBookingAsync(BookingRequest request);
    Task<Models.Booking> GetBookingByIdAsync(int id);
    Task<IEnumerable<Models.Booking>> GetCustomerBookingsAsync(int customerId);
    Task<IEnumerable<Models.Booking>> GetSessionBookingsAsync(int sessionId);
    Task<bool> CancelBookingAsync(int id);
    Task<Models.Booking> GetBookingWithTicketsAsync(int id);
}

public class BookingService : IBookingService
{
    private readonly BookingDbContext _context;
    private readonly IExternalServiceClient _externalServiceClient;
    private readonly ILogger<BookingService> _logger;

    public BookingService(
        BookingDbContext context,
        IExternalServiceClient externalServiceClient,
        ILogger<BookingService> logger)
    {
        _context = context;
        _externalServiceClient = externalServiceClient;
        _logger = logger;
    }

    public async Task<Models.Booking> CreateBookingAsync(BookingRequest request)
    {
        _logger.LogInformation($"Creating booking for customer {request.CustomerId}, session {request.SessionId}");

        // Validate customer exists
        if (!await _externalServiceClient.ValidateCustomerAsync(request.CustomerId))
            throw new InvalidOperationException($"Customer with id {request.CustomerId} not found");

        // Validate session exists
        if (!await _externalServiceClient.ValidateSessionAsync(request.SessionId))
            throw new InvalidOperationException($"Session with id {request.SessionId} not found");

        // Get session details for pricing
        var session = await _externalServiceClient.GetSessionAsync(request.SessionId);
        if (session == null)
            throw new InvalidOperationException("Cannot retrieve session details");

        // Calculate total price
        decimal totalPrice = request.SelectedSeats.Count * session.TicketPrice;
        decimal discount = 0;

        // Apply promo code discount if provided
        if (!string.IsNullOrEmpty(request.PromoCode))
        {
            if (request.PromoCode == "PROMO10")
                discount = totalPrice * 0.10m;
            else if (request.PromoCode == "PROMO20")
                discount = totalPrice * 0.20m;

            totalPrice -= discount;
        }

        // Create booking
        var booking = new Models.Booking
        {
            CustomerId = request.CustomerId,
            SessionId = request.SessionId,
            BookingDate = DateTime.UtcNow,
            Status = "Active",
            TotalPrice = totalPrice,
            PromoCode = request.PromoCode,
            Discount = discount,
            Tickets = new List<Ticket>()
        };

        // Create tickets for each selected seat
        foreach (var seat in request.SelectedSeats)
        {
            var ticket = new Ticket
            {
                SeatId = seat.SeatId,
                RowNumber = seat.RowNumber,
                SeatNumber = seat.SeatNumber,
                TicketCode = GenerateTicketCode(),
                Price = session.TicketPrice,
                Status = "Active"
            };

            booking.Tickets.Add(ticket);
        }

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Booking created with id {booking.Id}");
        return booking;
    }

    public async Task<Models.Booking> GetBookingByIdAsync(int id)
    {
        _logger.LogInformation($"Fetching booking {id}");
        return await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<IEnumerable<Models.Booking>> GetCustomerBookingsAsync(int customerId)
    {
        _logger.LogInformation($"Fetching bookings for customer {customerId}");
        return await _context.Bookings
            .Where(b => b.CustomerId == customerId)
            .Include(b => b.Tickets)
            .OrderByDescending(b => b.BookingDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Models.Booking>> GetSessionBookingsAsync(int sessionId)
    {
        _logger.LogInformation($"Fetching bookings for session {sessionId}");
        return await _context.Bookings
            .Where(b => b.SessionId == sessionId && b.Status == "Active")
            .Include(b => b.Tickets)
            .ToListAsync();
    }

    public async Task<bool> CancelBookingAsync(int id)
    {
        _logger.LogInformation($"Cancelling booking {id}");

        var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null)
            return false;

        if (booking.Status == "Cancelled")
            return true;

        booking.Status = "Cancelled";
        booking.CancellationDate = DateTime.UtcNow;

        foreach (var ticket in booking.Tickets)
        {
            ticket.Status = "Cancelled";
        }

        _context.Bookings.Update(booking);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<Models.Booking> GetBookingWithTicketsAsync(int id)
    {
        _logger.LogInformation($"Fetching booking {id} with tickets");
        return await _context.Bookings
            .Include(b => b.Tickets)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    private string GenerateTicketCode()
    {
        return $"TKT-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
    }
}